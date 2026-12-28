using System.Xml;
using System.Xml.Linq;

namespace Jen.Workshop;

// Original raster art remains separately addressable; the optional vector is preferred for display.
public sealed record SigilImage(byte[] Bytes, string MimeType);

internal static class SigilAssets
{
    internal const string SvgMimeType = "image/svg+xml";

    internal static bool IsCardPath(string? path) => IsAssetPath(path) &&
        Path.GetExtension(path!).ToLowerInvariant() is ".png" or ".jpg" or ".jpeg" or ".webp";

    internal static bool IsVectorPath(string? path) => IsAssetPath(path) &&
        Path.GetExtension(path!).Equals(".svg", StringComparison.OrdinalIgnoreCase);

    private static bool IsAssetPath(string? path) =>
        path is not null && path.StartsWith("images/", StringComparison.Ordinal) &&
        !path.Contains('\\') && !path.Contains(':') &&
        path.Split('/').All(part => part is not ("" or "." or ".."));

    internal static string CardMimeType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".webp" => "image/webp",
        _ => throw new InvalidDataException("Unsupported sigil card format.")
    };

    // Only static vector geometry is accepted from synchronized or imported collections. Rendering uses an
    // image URL, never inline markup; no scripts, external resources, CSS or DTDs.
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private static readonly HashSet<string> Elements = new(StringComparer.Ordinal)
    {
        "svg", "title", "desc", "g", "path", "circle", "ellipse", "line", "polyline", "polygon", "rect"
    };
    private static readonly HashSet<string> Attributes = new(StringComparer.Ordinal)
    {
        "id", "viewBox", "width", "height", "d", "fill", "fill-rule", "stroke",
        "stroke-width", "stroke-linecap", "stroke-linejoin", "stroke-dasharray",
        "stroke-dashoffset", "pathLength", "x", "y", "x1", "y1", "x2", "y2",
        "cx", "cy", "r", "rx", "ry", "points", "transform", "opacity", "visibility", "display"
    };

    internal static void ValidateVector(byte[] bytes)
    {
        if (bytes.Length == 0 || bytes.Length > 2 * 1024 * 1024)
            throw new InvalidDataException("Invalid sigil vector size.");
        try
        {
            using var stream = new MemoryStream(bytes, writable: false);
            using var reader = XmlReader.Create(stream, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
                MaxCharactersInDocument = 2 * 1024 * 1024
            });
            var doc = XDocument.Load(reader);
            if (doc.Root?.Name != Svg + "svg" || doc.DescendantNodes().OfType<XProcessingInstruction>().Any()
                || doc.Descendants().Any(element => element.Name.Namespace != Svg ||
                    !Elements.Contains(element.Name.LocalName) ||
                    element.Attributes().Any(a => !a.IsNamespaceDeclaration &&
                        (a.Name.Namespace != XNamespace.None ||
                         !Attributes.Contains(a.Name.LocalName) ||
                         a.Value.Contains("url(", StringComparison.OrdinalIgnoreCase)))))
                throw new InvalidDataException("Only static SVG geometry is supported.");
        }
        catch (XmlException ex)
        {
            throw new InvalidDataException("Invalid sigil SVG.", ex);
        }
    }
}
