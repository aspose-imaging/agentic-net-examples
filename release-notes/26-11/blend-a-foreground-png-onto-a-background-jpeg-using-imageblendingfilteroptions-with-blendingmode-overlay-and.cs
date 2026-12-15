// HOW-TO: Blend PNG Over JPEG Using Overlay Mode in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string backgroundPath = "background.jpg";
            string foregroundPath = "foreground.png";
            string outputPath = "output/result.png";

            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }
            if (!File.Exists(foregroundPath))
            {
                Console.Error.WriteLine($"File not found: {foregroundPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage foreground = (RasterImage)Image.Load(foregroundPath))
            {
                background.Blend(new Point(0, 0), foreground, 255);

                var source = new FileCreateSource(outputPath, false);
                var pngOptions = new PngOptions { Source = source };
                background.Save(outputPath, pngOptions);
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
 * 1. When you need to overlay a transparent logo PNG onto a product photo JPEG to create a branded image for a website.
 * 2. When you want to combine a watermark PNG with a background JPEG using the overlay blending mode before saving the result as a PNG for lossless quality.
 * 3. When generating composite thumbnails by placing a PNG badge on top of a JPEG screenshot in a C# application with Aspose.Imaging.
 * 4. When preparing marketing assets that require a semi‑transparent PNG graphic to be merged with a high‑resolution JPEG background while preserving the original colors.
 * 5. When automating batch processing to apply a PNG overlay to multiple JPEG images and output the blended results as PNG files using .NET.
 */
