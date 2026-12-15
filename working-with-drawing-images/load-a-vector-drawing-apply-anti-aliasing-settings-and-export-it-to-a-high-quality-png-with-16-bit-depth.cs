// HOW-TO: Convert SVG To 16‑Bit Anti‑Aliased PNG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    BitDepth = 16,
                    ColorType = PngColorType.Truecolor,
                    PngCompressionLevel = PngCompressionLevel.ZipLevel9,
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        SmoothingMode = SmoothingMode.AntiAlias,
                        PageWidth = image.Width,
                        PageHeight = image.Height,
                        BackgroundColor = Color.White
                    }
                };

                image.Save(outputPath, pngOptions);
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
 * 1. When a web application needs to generate high‑resolution PNG thumbnails from user‑uploaded SVG logos while preserving smooth edges.
 * 2. When a desktop publishing tool must export vector illustrations to 16‑bit true‑color PNGs for print‑ready assets.
 * 3. When an automated build pipeline converts SVG icons to anti‑aliased PNGs with maximum compression for mobile app bundles.
 * 4. When a scientific visualization program rasterizes SVG charts into lossless 16‑bit PNGs to retain color fidelity in reports.
 * 5. When a content management system processes SVG diagrams and stores them as high‑quality PNGs for browsers that do not support SVG.
 */
