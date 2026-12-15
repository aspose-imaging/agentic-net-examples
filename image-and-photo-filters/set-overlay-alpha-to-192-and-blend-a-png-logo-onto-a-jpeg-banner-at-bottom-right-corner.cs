// HOW-TO: Blend PNG Logo Onto JPEG Banner At Bottom Right With Alpha 192 In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string bannerPath = "Input\\banner.jpg";
        string logoPath = "Input\\logo.png";
        string outputPath = "Output\\merged.jpg";

        try
        {
            if (!File.Exists(bannerPath))
            {
                Console.Error.WriteLine($"File not found: {bannerPath}");
                return;
            }

            if (!File.Exists(logoPath))
            {
                Console.Error.WriteLine($"File not found: {logoPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage banner = (RasterImage)Image.Load(bannerPath))
            using (RasterImage logo = (RasterImage)Image.Load(logoPath))
            {
                int posX = banner.Width - logo.Width;
                int posY = banner.Height - logo.Height;
                Point location = new Point(posX, posY);

                banner.Blend(location, logo, logo.Bounds, 192);

                JpegOptions options = new JpegOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                banner.Save(outputPath, options);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to add a semi‑transparent company logo to the corner of a promotional JPEG banner for web advertising.
 * 2. When you want to programmatically overlay a PNG watermark with 75 % opacity onto product images before uploading them to an e‑commerce site.
 * 3. When you must combine a high‑resolution JPEG background with a PNG badge at the bottom‑right corner for generating dynamic social media graphics.
 * 4. When you are creating automated email newsletters and need to merge a PNG logo onto a JPEG header image while preserving JPEG compression.
 * 5. When you are building a batch process that stamps a transparent PNG logo onto multiple JPEG banners for a mobile app splash screen.
 */
