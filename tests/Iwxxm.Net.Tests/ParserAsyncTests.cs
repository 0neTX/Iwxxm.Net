using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The asynchronous entry points of <see cref="IwxxmParser"/>: asynchronous I/O, same results and limits as the synchronous API.</summary>
    public sealed class ParserAsyncTests
    {
        private static readonly string MetarPath = Path.Combine("Samples", "wmo-examples", "metar-A3-1.xml");
        private static readonly string BulletinPath = Path.Combine("Samples", "wmo-examples", "metar-NIL-collect.xml");

        [Fact]
        public async Task ProcessAsync_EqualsTheSynchronousResult()
        {
            Result<IwxxmDocument> expected = IwxxmParser.Default.ProcessFile(MetarPath);
            Assert.True(expected.IsSuccess);

            using (var stream = File.OpenRead(MetarPath))
            {
                Result<IwxxmDocument> actual = await IwxxmParser.Default.ProcessAsync(stream);

                Assert.True(actual.IsSuccess, string.Join(" | ", actual.Errors));
                Assert.Equal(expected.Value.Id, actual.Value.Id);
                Assert.Equal(expected.Value.ReportType, actual.Value.ReportType);
                Assert.Equal(expected.Value.GetType(), actual.Value.GetType());
                Assert.Equal(expected.Warnings.Count, actual.Warnings.Count);
            }
        }

        [Fact]
        public async Task ExportsAndFileVariants_EqualTheSynchronousResults()
        {
            IwxxmParser parser = IwxxmParser.Default;

            using (var stream = File.OpenRead(MetarPath))
                Assert.Equal(parser.ProcessFileToGeoJson(MetarPath).Value, (await parser.ProcessToGeoJsonAsync(stream)).Value);
            using (var stream = File.OpenRead(MetarPath))
                Assert.Equal(parser.ProcessFileToCsv(MetarPath).Value, (await parser.ProcessToCsvAsync(stream)).Value);

            Assert.Equal(parser.ProcessFileToGeoJson(MetarPath).Value, (await parser.ProcessFileToGeoJsonAsync(MetarPath)).Value);
            Assert.Equal(parser.ProcessFileToCsv(MetarPath).Value, (await parser.ProcessFileToCsvAsync(MetarPath)).Value);
            Assert.Equal(parser.ProcessFile(MetarPath).Value.Id, (await parser.ProcessFileAsync(MetarPath)).Value.Id);

            Result<Metar> typed;
            using (var stream = File.OpenRead(MetarPath))
                typed = await parser.ProcessAsAsync<Metar>(stream);
            Assert.True(typed.IsSuccess, string.Join(" | ", typed.Errors));
            Assert.True((await parser.ProcessFileAsAsync<Metar>(MetarPath)).IsSuccess);

            Result<MeteorologicalBulletin> bulletin = await parser.ProcessBulletinFileAsync(BulletinPath);
            Assert.Equal(parser.ProcessBulletinFile(BulletinPath).Value.Id, bulletin.Value.Id);
            using (var stream = File.OpenRead(BulletinPath))
                Assert.Equal(bulletin.Value.Id, (await parser.ProcessBulletinAsync(stream)).Value.Id);
        }

        [Fact]
        public async Task Failures_AreReturnedLikeTheSynchronousApi()
        {
            Result<IwxxmDocument> missing = await IwxxmParser.Default.ProcessFileAsync("does-not-exist.xml");
            Assert.Equal("FILE-NOT-FOUND", Assert.Single(missing.Errors).Code);

            using (var empty = new MemoryStream())
                Assert.Equal("STREAM-EMPTY", Assert.Single((await IwxxmParser.Default.ProcessAsync(empty)).Errors).Code);
        }

        [Fact]
        public void NullArguments_ThrowAtTheCall()
        {
            Assert.Throws<ArgumentNullException>(() => { _ = IwxxmParser.Default.ProcessAsync(null!); });
            Assert.Throws<ArgumentException>(() => { _ = IwxxmParser.Default.ProcessFileAsync(" "); });
        }

        [Fact]
        public async Task CancelledBeforeTheRead_ThrowsAndReadsNothing()
        {
            using (var cts = new CancellationTokenSource())
            using (var stream = new SlowStream(File.ReadAllBytes(MetarPath), chunk: 100))
            {
                cts.Cancel();
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IwxxmParser.Default.ProcessAsync(stream, cts.Token));
                Assert.Equal(0, stream.ReadCalls);
            }

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IwxxmParser.Default.ProcessFileAsync(MetarPath, new CancellationToken(true)));
        }

        [Fact]
        public async Task CancelledMidStream_ThrowsInsteadOfReturningAResult()
        {
            using (var cts = new CancellationTokenSource())
            using (var stream = new SlowStream(File.ReadAllBytes(MetarPath), chunk: 100, onRead: calls => { if (calls == 2) cts.Cancel(); }))
            {
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IwxxmParser.Default.ProcessToGeoJsonAsync(stream, null, cts.Token));
                Assert.True(stream.ReadCalls >= 2 && stream.ReadCalls < 10, "reading must stop after the cancellation");
            }
        }

        [Fact]
        public async Task SizeLimit_IsStillEnforced_ForNonSeekableStreams()
        {
            IwxxmParser parser = new IwxxmParserBuilder().WithOptions(new IwxxmParserOptions(maxDocumentBytes: 1000)).Build();
            using (var stream = new SlowStream(File.ReadAllBytes(MetarPath), chunk: 400, seekable: false))
            {
                Result<IwxxmDocument> result = await parser.ProcessAsync(stream);
                Assert.Equal("XML-SIZE-LIMIT", Assert.Single(result.Errors).Code);
            }

            using (var stream = File.OpenRead(MetarPath))
                Assert.Equal("XML-SIZE-LIMIT", Assert.Single((await parser.ProcessAsync(stream)).Errors).Code);
        }

        [Fact]
        public async Task CancellationNotRequestedByTheCaller_IsAReadFailure_LikeTheSyncApi()
        {
            byte[] data = File.ReadAllBytes(MetarPath);
            void Timeout(int calls) { if (calls == 2) throw new TaskCanceledException("the network read timed out"); }

            using (var stream = new SlowStream(data, chunk: 100, onRead: Timeout))
            {
                Result<IwxxmDocument> result = await IwxxmParser.Default.ProcessAsync(stream);
                Assert.Equal(IwxxmErrorCodes.StreamReadError, Assert.Single(result.Errors).Code);
            }

            using (var stream = new SlowStream(data, chunk: 100, onRead: Timeout))
                Assert.Equal(IwxxmErrorCodes.StreamReadError, Assert.Single(IwxxmParser.Default.Process(stream).Errors).Code);
        }

        private sealed class SlowStream : Stream
        {
            private readonly byte[] _data;
            private readonly int _chunk;
            private readonly bool _seekable;
            private readonly Action<int>? _onRead;
            private int _position;

            public SlowStream(byte[] data, int chunk, bool seekable = false, Action<int>? onRead = null)
            {
                _data = data;
                _chunk = chunk;
                _seekable = seekable;
                _onRead = onRead;
            }

            public int ReadCalls { get; private set; }

            public override bool CanRead => true;
            public override bool CanSeek => _seekable;
            public override bool CanWrite => false;
            public override long Length => _seekable ? _data.Length : throw new NotSupportedException();
            public override long Position
            {
                get => _seekable ? _position : throw new NotSupportedException();
                set => throw new NotSupportedException();
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                ReadCalls++;
                _onRead?.Invoke(ReadCalls);
                int n = Math.Min(Math.Min(count, _chunk), _data.Length - _position);
                Array.Copy(_data, _position, buffer, offset, n);
                _position += n;
                return n;
            }

            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
                Task.FromResult(Read(buffer, offset, count));

            public override void Flush() { }
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        }
    }
}
