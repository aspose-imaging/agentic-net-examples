// HOW-TO: Align SVG Resolution to 300 DPI When Saving as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
        string inputPath = "input.svg";
        string outputPath = "output/output.png";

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
                int dpi = 300;

                PngOptions pngOptions = new PngOptions();
                SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = image.Width,
                    PageHeight = image.Height
                };
                pngOptions.VectorRasterizationOptions = rasterOptions;
                pngOptions.ResolutionSettings = new ResolutionSetting(dpi, dpi);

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
 * 1. When you need to generate high‑resolution PNGs from SVG logos for print media, ensuring the output uses a specific DPI.
 * 2. When converting user‑uploaded SVG diagrams to PNG thumbnails for a web portal and you must keep the DPI consistent across all images.
 * 3. When preparing SVG icons for inclusion in a PDF report and you require the rasterized PNGs to match the document’s 300 dpi setting.
 * 4. When automating batch processing of SVG assets for a mobile app and need each PNG to have the same resolution to avoid scaling artifacts.
 * 5. When integrating Aspose.Imaging into a CI pipeline to validate that SVG to PNG conversions maintain the expected DPI for quality assurance.
 */
