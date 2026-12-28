using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Iwxxm.Net.Application.Ports.Out;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The contract of <c>ExportTo</c> and <c>ExportToAsync</c>: eager validation, no partial output, cancellation, read-only streams, byte equality.</summary>
    public sealed class GeoJsonExportToDestinationTests
    {
        private const string SigwxPath = "Samples/wmo-examples/WAFS-Example.xml";
        private const string MetarPath = "Samples/wmo-examples/metar-A3-1.xml";
        private const string BulletinPath = "Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml";

        private static readonly Encoding Utf8 = new UTF8Encoding(false);

        private static IwxxmDocument Document(string path = SigwxPath) => IwxxmParser.ParseFile(path).Value;

        private static IwxxmGeoJsonExporter FailingExporter() =>
            new IwxxmParserBuilder().UseGeoJsonExporter(new ThrowingExporter()).BuildGeoJsonExporter();

        [Fact]
        public void ExportToAsync_NullArguments_ThrowAtTheCallNotThroughTheTask()
        {
            IwxxmDocument document = Document();
            IwxxmGeoJsonExporter exporter = IwxxmGeoJsonExporter.Default;

            Assert.Throws<ArgumentNullException>(() => { Task unused = exporter.ExportToAsync(document, (Stream)null!); });
            Assert.Throws<ArgumentNullException>(() => { Task unused = exporter.ExportToAsync(document, (TextWriter)null!); });
            Assert.Throws<ArgumentNullException>(() => { Task unused = exporter.ExportToAsync(null!, new MemoryStream()); });
            Assert.Throws<ArgumentNullException>(() => { Task unused = exporter.ExportToAsync(null!, new StringWriter()); });
        }

        [Fact]
        public async Task FailedExport_ReturnsTheFailureAndWritesNothing()
        {
            IwxxmDocument document = Document();
            IwxxmGeoJsonExporter exporter = FailingExporter();

            var writer = new RecordingWriter();
            var stream = new RecordingStream();

            Result<long>[] results =
            {
                exporter.ExportTo(document, writer),
                exporter.ExportTo(document, stream),
                await exporter.ExportToAsync(document, writer),
                await exporter.ExportToAsync(document, stream),
            };

            foreach (Result<long> result in results)
            {
                Assert.True(result.IsFailure);
                Assert.Equal(IwxxmErrorCodes.GeoJsonExportError, Assert.Single(result.Errors).Code);
            }

            Assert.Equal(0, writer.Writes);
            Assert.Equal(0, stream.Writes);
        }

        [Fact]
        public async Task CancelledToken_RaisesOperationCanceledAndWritesNothing()
        {
            IwxxmDocument document = Document();
            using (var cts = new CancellationTokenSource())
            {
                cts.Cancel();
                var writer = new RecordingWriter();
                var stream = new RecordingStream();

                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IwxxmGeoJsonExporter.Default.ExportToAsync(document, writer, null, cts.Token));
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IwxxmGeoJsonExporter.Default.ExportToAsync(document, stream, null, cts.Token));

                // Cancellation wins over an export failure: it is raised, never returned as a failed Result.
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => FailingExporter().ExportToAsync(document, stream, null, cts.Token));

                Assert.Equal(0, writer.Writes);
                Assert.Equal(0, stream.Writes);
            }
        }

        [Fact]
        public async Task ReadOnlyStream_IsAnIOExceptionWithAClearMessageAndNothingIsWritten()
        {
            IwxxmDocument document = Document();
            using (var stream = new MemoryStream(new byte[0], writable: false))
            {
                IOException sync = Assert.Throws<IOException>(() => IwxxmGeoJsonExporter.Default.ExportTo(document, stream));
                IOException async = await Assert.ThrowsAsync<IOException>(() => IwxxmGeoJsonExporter.Default.ExportToAsync(document, stream));

                Assert.Contains("not writable", sync.Message);
                Assert.Contains("not writable", async.Message);
            }

            var closed = new MemoryStream();
            closed.Dispose();
            Assert.Throws<IOException>(() => IwxxmGeoJsonExporter.Default.ExportTo(document, closed));
        }

        [Theory]
        [InlineData(MetarPath)]
        [InlineData(SigwxPath)]
        [InlineData(BulletinPath)]
        public async Task Output_EqualsTheStringExportByteForByte(string path)
        {
            IwxxmDocument document = path == BulletinPath ? IwxxmParser.ParseBulletinFile(path).Value : Document(path);

            foreach (GeoJsonExportOptions options in new[] { GeoJsonExportOptions.Default, GeoJsonExportOptions.Pretty })
            {
                string expected = IwxxmGeoJsonExporter.ToGeoJson(document, options).Value;
                byte[] expectedBytes = Utf8.GetBytes(expected);

                using (var stream = new MemoryStream())
                {
                    Assert.Equal(expectedBytes.Length, IwxxmGeoJsonExporter.Default.ExportTo(document, stream, options).Value);
                    Assert.Equal(expectedBytes, stream.ToArray());
                }

                using (var stream = new MemoryStream())
                {
                    await IwxxmGeoJsonExporter.Default.ExportToAsync(document, stream, options);
                    Assert.Equal(expectedBytes, stream.ToArray());
                }

                var writer = new StringWriter();
                IwxxmGeoJsonExporter.Default.ExportTo(document, writer, options);
                Assert.Equal(expected, writer.ToString());

                var asyncWriter = new StringWriter();
                await IwxxmGeoJsonExporter.Default.ExportToAsync(document, asyncWriter, options);
                Assert.Equal(expected, asyncWriter.ToString());
            }
        }

        private sealed class ThrowingExporter : IGeoJsonExporter
        {
            public string Export(IwxxmDocument document, GeoJsonExportOptions options) =>
                throw new InvalidOperationException("Simulated exporter failure.");

            public GeoJsonFeatureCollectionDto Build(IwxxmDocument document, GeoJsonExportOptions? options) =>
                throw new InvalidOperationException("Simulated exporter failure.");
        }

        private sealed class RecordingWriter : StringWriter
        {
            public int Writes { get; private set; }

            public override void Write(string? value)
            {
                Writes++;
                base.Write(value);
            }

            public override Task WriteAsync(string? value)
            {
                Writes++;
                return base.WriteAsync(value);
            }
        }

        private sealed class RecordingStream : MemoryStream
        {
            public int Writes { get; private set; }

            public override void Write(byte[] buffer, int offset, int count)
            {
                Writes++;
                base.Write(buffer, offset, count);
            }

            public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                Writes++;
                return base.WriteAsync(buffer, offset, count, cancellationToken);
            }
        }
    }
}
