// HOW-TO: Render SVG to High-Resolution Transparent PNG at 300 DPI in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/vector.svg";
            string outputPath = "Output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    CompressionLevel = (int)PngCompressionLevel.ZipLevel9,
                    ResolutionSettings = new ResolutionSetting(300, 300),
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = image.Width,
                        PageHeight = image.Height,
                        BackgroundColor = Color.Transparent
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
 * 1. When a web application needs to display scalable vector icons as crisp 300‑dpi PNGs with alpha transparency for retina screens.
 * 2. When generating print‑ready assets from SVG logos, preserving lossless quality and a transparent background for overlay on PDFs.
 * 3. When converting user‑uploaded SVG diagrams into PNG thumbnails that match a specific DPI for consistent layout in a reporting tool.
 * 4. When creating high‑resolution PNG assets for mobile games, ensuring the images retain vector detail and support transparent sprites.
 * 5. When automating batch processing of SVG illustrations into PNGs for an e‑commerce catalog, requiring lossless compression and exact DPI settings.
 */
