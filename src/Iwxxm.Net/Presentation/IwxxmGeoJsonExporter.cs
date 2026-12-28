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
        /// Builds the typed <c>FeatureCollection</c> of <paramref name="document"/>, the same tree that <see cref="Export"/> serializes,
        /// without the text and the JSON round trip.
        /// </summary>
        /// <remarks>
        /// Serializing the value with <c>GeoJsonSerializerOptions.Create(indented)</c> gives exactly the text of <see cref="Export"/> for
        /// the same options (<see cref="GeoJsonExportOptions.Indented"/> selects the layout of the text;
        /// <see cref="GeoJsonExportOptions.IncludeBoundingBox"/> is honoured here too). The tree is a new object per call.
        /// </remarks>
        /// <returns>
        /// The collection, or a failure with <see cref="IwxxmErrorCodes.GeoJsonExportError"/>
        /// (<see cref="ErrorCategory.DomainMapping"/>, located at the document id) when the exporter threw or returned nothing.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c> (a programming error).</exception>
        public Result<GeoJsonFeatureCollectionDto> ExportFeatureCollection(IwxxmDocument document, GeoJsonExportOptions? options = null)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            try
            {
                GeoJsonFeatureCollectionDto collection = _exporter.Build(document, options ?? GeoJsonExportOptions.Default);
                if (collection == null)
                {
                    return Result<GeoJsonFeatureCollectionDto>.Failure(
                        IwxxmErrorCodes.GeoJsonExportError,
                        "The GeoJSON exporter returned no document.",
                        ErrorCategory.DomainMapping,
                        document.Id);
                }

                return Result<GeoJsonFeatureCollectionDto>.Success(collection);
            }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                return Result<GeoJsonFeatureCollectionDto>.Failure(
                    IwxxmErrorCodes.GeoJsonExportError,
                    $"The GeoJSON export failed: {ex.Message}",
                    ErrorCategory.DomainMapping,
                    document.Id);
            }
        }

        /// <summary>
        /// Gets the <c>metadata</c> member of the collection of <paramref name="document"/>: the report identification and, for a
        /// bulletin, the bulletin identifier, the report count and one <see cref="SigwxReportMetadata"/> per SIGWX chart.
        /// </summary>
        /// <remarks>It is the <see cref="GeoJsonFeatureCollectionDto.Metadata"/> of <see cref="ExportFeatureCollection"/>.</remarks>
        /// <returns>The metadata, or the failure of <see cref="ExportFeatureCollection"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c>.</exception>
        public Result<MetadataProperties> ExportMetadata(IwxxmDocument document)
        {
            Result<GeoJsonFeatureCollectionDto> collection = ExportFeatureCollection(document);
            return collection.IsFailure
                ? Result<MetadataProperties>.Failure(collection.Errors)
                : Result<MetadataProperties>.Success(collection.Value.Metadata);
        }

        /// <summary>
        /// Writes the GeoJSON of <paramref name="document"/> to <paramref name="writer"/>. The text is produced in full before
        /// anything is written (the document is not streamed), so a failed export writes nothing.
        /// </summary>
        /// <param name="document">The document to export.</param>
        /// <param name="writer">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <returns>The number of characters written, or the failure of <see cref="Export"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> or <paramref name="writer"/> is <c>null</c>.</exception>
        /// <exception cref="IOException">The writer failed; an error of the destination is not an export failure.</exception>
        public Result<long> ExportTo(IwxxmDocument document, TextWriter writer, GeoJsonExportOptions? options = null)
        {
            RequireArguments(document, writer, nameof(writer));

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            writer.Write(exported.Value);
            return Result<long>.Success(exported.Value.Length);
        }

        /// <summary>
        /// Writes the GeoJSON of <paramref name="document"/> to <paramref name="stream"/> as UTF-8 without a byte order mark.
        /// The text is produced in full before anything is written (the document is not streamed), so a failed export writes nothing.
        /// </summary>
        /// <param name="document">The document to export.</param>
        /// <param name="stream">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <returns>The number of bytes written, or the failure of <see cref="Export"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> or <paramref name="stream"/> is <c>null</c>.</exception>
        /// <exception cref="IOException">The stream is not writable (read-only or closed), or it failed; an error of the destination is not an export failure.</exception>
        public Result<long> ExportTo(IwxxmDocument document, Stream stream, GeoJsonExportOptions? options = null)
        {
            RequireArguments(document, stream, nameof(stream));
            RequireWritable(stream);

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
        /// <param name="cancellationToken">
        /// Checked before the text is produced and again before it is written; the text itself is produced synchronously.
        /// </param>
        /// <returns>The number of characters written, or the failure of <see cref="Export"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="document"/> or <paramref name="writer"/> is <c>null</c>; thrown at the call, not through the returned task.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The token was cancelled before the write started (a cancellation is raised, never returned as a failed
        /// <see cref="Result{T}"/>); nothing was written. A <see cref="TextWriter"/> write cannot be cancelled once started.
        /// </exception>
        /// <exception cref="IOException">The writer failed; an error of the destination is not an export failure.</exception>
        public Task<Result<long>> ExportToAsync(IwxxmDocument document, TextWriter writer, GeoJsonExportOptions? options = null, CancellationToken cancellationToken = default)
        {
            RequireArguments(document, writer, nameof(writer));
            return ExportToCoreAsync(document, writer, options, cancellationToken);
        }

        /// <summary>Asynchronous form of <see cref="ExportTo(IwxxmDocument, Stream, GeoJsonExportOptions?)"/>.</summary>
        /// <param name="document">The document to export.</param>
        /// <param name="stream">The destination; it is not flushed or disposed.</param>
        /// <param name="options">The export options; <see cref="GeoJsonExportOptions.Default"/> when <c>null</c>.</param>
        /// <param name="cancellationToken">
        /// Checked before the text is produced and passed to the write; the text itself is produced synchronously.
        /// </param>
        /// <returns>The number of bytes written, or the failure of <see cref="Export"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="document"/> or <paramref name="stream"/> is <c>null</c>; thrown at the call, not through the returned task.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The token was cancelled (a cancellation is raised, never returned as a failed <see cref="Result{T}"/>). A token
        /// cancelled before the call writes nothing; one cancelled during the write can leave the stream partly written.
        /// </exception>
        /// <exception cref="IOException">The stream is not writable (read-only or closed), or it failed; an error of the destination is not an export failure.</exception>
        public Task<Result<long>> ExportToAsync(IwxxmDocument document, Stream stream, GeoJsonExportOptions? options = null, CancellationToken cancellationToken = default)
        {
            RequireArguments(document, stream, nameof(stream));
            return ExportToCoreAsync(document, stream, options, cancellationToken);
        }

        private async Task<Result<long>> ExportToCoreAsync(IwxxmDocument document, TextWriter writer, GeoJsonExportOptions? options, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            cancellationToken.ThrowIfCancellationRequested();
            await writer.WriteAsync(exported.Value).ConfigureAwait(false);
            return Result<long>.Success(exported.Value.Length);
        }

        private async Task<Result<long>> ExportToCoreAsync(IwxxmDocument document, Stream stream, GeoJsonExportOptions? options, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequireWritable(stream);

            Result<string> exported = Export(document, options);
            if (exported.IsFailure)
                return Result<long>.Failure(exported.Errors);

            byte[] bytes = Utf8.GetBytes(exported.Value);
            await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);
            return Result<long>.Success(bytes.Length);
        }

        private static void RequireArguments(IwxxmDocument document, object destination, string destinationName)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));
            if (destination == null)
                throw new ArgumentNullException(destinationName);
        }

        private static void RequireWritable(Stream stream)
        {
            if (!stream.CanWrite)
                throw new IOException("The destination stream is not writable (it is read-only or closed).");
        }

        /// <summary>Serializes <paramref name="document"/> to an RFC 7946 GeoJSON <c>FeatureCollection</c> using <see cref="Default"/>.</summary>
        /// <returns>See <see cref="Export"/>: the GeoJSON text or a <see cref="IwxxmErrorCodes.GeoJsonExportError"/> failure.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c>.</exception>
        public static Result<string> ToGeoJson(IwxxmDocument document, GeoJsonExportOptions? options = null) =>
            Default.Export(document, options);

        /// <summary>Builds the typed <c>FeatureCollection</c> of <paramref name="document"/> using <see cref="Default"/>.</summary>
        /// <returns>See <see cref="ExportFeatureCollection"/>: the collection or a <see cref="IwxxmErrorCodes.GeoJsonExportError"/> failure.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c>.</exception>
        public static Result<GeoJsonFeatureCollectionDto> ToFeatureCollection(IwxxmDocument document, GeoJsonExportOptions? options = null) =>
            Default.ExportFeatureCollection(document, options);

        /// <summary>Gets the <c>metadata</c> member of the collection of <paramref name="document"/> using <see cref="Default"/>. It builds the whole collection and returns its <c>metadata</c> member, so the cost grows with the number of features.</summary>
        /// <returns>See <see cref="ExportMetadata"/>: the metadata or a <see cref="IwxxmErrorCodes.GeoJsonExportError"/> failure.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="document"/> is <c>null</c>.</exception>
        public static Result<MetadataProperties> ToMetadata(IwxxmDocument document) =>
            Default.ExportMetadata(document);
    }
}
