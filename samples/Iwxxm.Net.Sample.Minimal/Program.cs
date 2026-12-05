using System;
using System.Globalization;
using System.Text.Json;
using Iwxxm.Net;
using Iwxxm.Net.Reports;

// The most common use of Iwxxm.Net: parse an IWXXM file, look at what it is, and get its GeoJSON.
// Usage: Iwxxm.Net.Sample.Minimal <iwxxm-file.xml>

if (args.Length != 1 || args[0] == "-h" || args[0] == "--help")
{
    Console.Error.WriteLine("Usage: Iwxxm.Net.Sample.Minimal <iwxxm-file.xml>");
    return args.Length == 1 ? 0 : 2;
}

// Parsing never throws for a bad document: the result carries the errors and the warnings.
Result<IwxxmDocument> parsed = IwxxmParser.ParseFile(args[0]);

foreach (ValidationError warning in parsed.Warnings)
    Console.Error.WriteLine($"warning: {warning}");

if (parsed.IsFailure)
{
    foreach (ValidationError error in parsed.Errors)
        Console.Error.WriteLine($"error:   {error}");
    return 1;
}

IwxxmDocument document = parsed.Value;
Console.WriteLine($"Report type: {document.ReportType}");
Console.WriteLine($"Issue time:  {document.IssueTimeUtc.ToString("u", CultureInfo.InvariantCulture)}");

// The same document as RFC 7946 GeoJSON (one feature per geometry; a report without geometry gives features without one).
Result<string> geoJson = IwxxmGeoJsonExporter.ToGeoJson(document, GeoJsonExportOptions.Pretty);
if (geoJson.IsFailure)
{
    Console.Error.WriteLine($"error:   {geoJson.Errors[0]}");
    return 1;
}

using (JsonDocument json = JsonDocument.Parse(geoJson.Value))
    Console.WriteLine($"GeoJSON:     {json.RootElement.GetProperty("features").GetArrayLength()} feature(s)");

Console.WriteLine(geoJson.Value);
return 0;
