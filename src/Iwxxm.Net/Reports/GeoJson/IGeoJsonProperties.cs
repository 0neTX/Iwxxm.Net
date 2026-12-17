namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Marks a DTO whose members are the <c>properties</c> of a GeoJSON feature (or of the root <c>metadata</c>).
    /// The GeoJSON binder accepts only these types, so a builder cannot bind to an arbitrary class.
    /// </summary>
    public interface IGeoJsonProperties
    {
    }
}
