using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Iwxxm.Net.Application.Ports.Out;
using Iwxxm.Net.Extensibility;
using Iwxxm.Net.Reports;

namespace Iwxxm.Net
{
    /// <summary>
    /// Public facade for exporting any parsed <see cref="IwxxmDocument"/> Domain Aggregate Root into an RFC 7946
    /// GeoJSON <c>FeatureCollection</c> string (<c>[longitude, latitude]</c> axis order) suitable for web mapping
    /// engines (OpenLayers, Mapbox GL, Leaflet, QGIS).
    /// </summary>
    /// <remarks>
    /// Instances are created by <see cref="IwxxmParserBuilder.BuildGeoJsonExporter"/> and delegate to the outbound
    /// <see cref="IGeoJsonExporter"/> port, applying <see cref="GeoJsonExportOptions.Default"/> when no options are given.
    /// <see cref="ToGeoJson"/> is a convenience wrapper over <see cref="Default"/>. An exporter failure is a value, like
    /// every other failure of the library: <see cref="Export"/> returns a <see cref="Result{T}"/> and throws only for a
    /// <c>null</c> document. This is the single place that decides what an export failure is; the
    /// <c>*ToGeoJson</c> members of <see cref="IwxxmParser"/> reuse it.
    /// </remarks>
    public sealed class IwxxmGeoJsonExporter
    {
        private static readonly Lazy<IwxxmGeoJsonExporter> DefaultInstance =
            new Lazy<IwxxmGeoJsonExporter>(() => new IwxxmParserBuilder().BuildGeoJsonExporter(), isThreadSafe: true);

        private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        private readonly IGeoJsonExporter _exporter;

        /// <summary>Initializes a facade over the given outbound exporter.</summary>
        internal IwxxmGeoJsonExporter(IGeoJsonExporter exporter)
        {
            _exporter = exporter ?? throw new ArgumentNullException(nameof(exporter));
        }

        /// <summary>Gets the shared instance built with the default RFC 7946 exporter.</summary>
        public static IwxxmGeoJsonExporter Default => DefaultInstance.Value;

        /// <summary>
        /// Serializes <paramref name="document"/> to an RFC 7946 GeoJSON <c>FeatureCollection</c>.
        /// </summary>
        /// <returns>
        /// The GeoJSON text, or a failure with <see cref="IwxxmErrorCodes.GeoJsonExportError"/>
        /// (<see cref="ErrorCategory.DomainMapping"/>, located at the document id) when the exporter threw or returned nothing.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c> (a programming error).</exception>
        public Result<string> Export(IwxxmDocument document, GeoJsonExportOptions? options = null)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            try
            {
                string json = _exporter.Export(document, options ?? GeoJsonExportOptions.Default);
                if (json == null)
                {
                    return Result<string>.Failure(
                        IwxxmErrorCodes.GeoJsonExportError,
                        "The GeoJSON exporter returned no document.",
                        ErrorCategory.DomainMapping,
                        document.Id);
                }

                return Result<string>.Success(json);
            }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                return Result<string>.Failure(
                    IwxxmErrorCodes.GeoJsonExportError,
                    $"The GeoJSON export failed: {ex.Message}",
                    ErrorCategory.DomainMapping,
                    document.Id);
            }
        }

        /// <summary>
        /// Writes the GeoJSON of <paramref name="document"/> to <paramref name="writer"/>. The text is produced in full before
        /// anything is written, so a failed export writes nothing.
        /// </summary>
        /// <param name="document">The document to export.</param>
        /// <param name="writer">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <returns>The number of characters written, or the failure of <see cref="Export"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> or <paramref name="writer"/> is <c>null</c>.</exception>
        /// <exception cref="IOException">The writer failed; an error of the destination is not an export failure.</exception>
        public Result<long> ExportTo(IwxxmDocument document, TextWriter writer, GeoJsonExportOptions? options = null)
        {
            if (writer == null)
                throw new ArgumentNullException(nameof(writer));

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            writer.Write(exported.Value);
            return Result<long>.Success(exported.Value.Length);
        }

        /// <summary>
        /// Writes the GeoJSON of <paramref name="document"/> to <paramref name="stream"/> as UTF-8 without a byte order mark.
        /// The text is produced in full before anything is written, so a failed export writes nothing.
        /// </summary>
        /// <param name="document">The document to export.</param>
        /// <param name="stream">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <returns>The number of bytes written, or the failure of <see cref="Export"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> or <paramref name="stream"/> is <c>null</c>.</exception>
        /// <exception cref="IOException">The stream failed; an error of the destination is not an export failure.</exception>
        public Result<long> ExportTo(IwxxmDocument document, Stream stream, GeoJsonExportOptions? options = null)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            byte[] bytes = Utf8.GetBytes(exported.Value);
            stream.Write(bytes, 0, bytes.Length);
            return Result<long>.Success(bytes.Length);
        }

        /// <summary>Asynchronous form of <see cref="ExportTo(IwxxmDocument, TextWriter, GeoJsonExportOptions?)"/>.</summary>
        /// <param name="document">The document to export.</param>
        /// <param name="writer">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <param name="cancellationToken">Cancels the write to the destination (the text itself is produced synchronously).</param>
        public async Task<Result<long>> ExportToAsync(IwxxmDocument document, TextWriter writer, GeoJsonExportOptions? options = null, CancellationToken cancellationToken = default)
        {
            if (writer == null)
                throw new ArgumentNullException(nameof(writer));

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            cancellationToken.ThrowIfCancellationRequested();
            await writer.WriteAsync(exported.Value).ConfigureAwait(false);
            return Result<long>.Success(exported.Value.Length);
        }

        /// <summary>Asynchronous form of <see cref="ExportTo(IwxxmDocument, Stream, GeoJsonExportOptions?)"/>.</summary>
        /// <param name="document">The document to export.</param>
        /// <param name="stream">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <param name="cancellationToken">Cancels the write to the destination (the text itself is produced synchronously).</param>
        public async Task<Result<long>> ExportToAsync(IwxxmDocument document, Stream stream, GeoJsonExportOptions? options = null, CancellationToken cancellationToken = default)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            byte[] bytes = Utf8.GetBytes(exported.Value);
            await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);
            return Result<long>.Success(bytes.Length);
        }

        /// <summary>Serializes <paramref name="document"/> to an RFC 7946 GeoJSON <c>FeatureCollection</c> using <see cref="Default"/>.</summary>
        /// <returns>See <see cref="Export"/>: the GeoJSON text or a <see cref="IwxxmErrorCodes.GeoJsonExportError"/> failure.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c>.</exception>
        public static Result<string> ToGeoJson(IwxxmDocument document, GeoJsonExportOptions? options = null) =>
            Default.Export(document, options);
    }
}
