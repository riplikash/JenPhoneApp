using Android.Graphics;
using Jen.Workshop;

namespace Jen.App;

// Display-sized derivatives avoid sending nine full-resolution PNGs (often tens
// of megabytes) through the Blazor bridge. Original files remain untouched.
public static class SigilImagePreview
{
    public static string? Create(SigilImage image, int maximumSide) =>
        image.MimeType == "image/svg+xml"
            ? "data:image/svg+xml;base64," + Convert.ToBase64String(image.Bytes)
            : Create(image.Bytes, maximumSide);

    public static string? Create(byte[] bytes, int maximumSide)
    {
        using var bounds = new BitmapFactory.Options { InJustDecodeBounds = true };
        BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, bounds)?.Dispose();
        if (bounds.OutWidth <= 0 || bounds.OutHeight <= 0) return null;
        int sample = 1;
        while (Math.Max(bounds.OutWidth, bounds.OutHeight) / (sample * 2) >= maximumSide)
            sample *= 2;
        using var options = new BitmapFactory.Options { InSampleSize = sample };
        using var decoded = BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, options);
        if (decoded is null) return null;
        var scale = Math.Min(1.0, (double)maximumSide / Math.Max(decoded.Width, decoded.Height));
        using var output = new MemoryStream();
        if (scale < 1.0)
        {
            using var scaled = Bitmap.CreateScaledBitmap(decoded, Math.Max(1, (int)(decoded.Width * scale)),
                Math.Max(1, (int)(decoded.Height * scale)), true);
            if (!scaled.Compress(Bitmap.CompressFormat.Webp!, 88, output)) return null;
        }
        else if (!decoded.Compress(Bitmap.CompressFormat.Webp!, 88, output)) return null;

        return "data:image/webp;base64," + Convert.ToBase64String(output.ToArray());
    }
}
