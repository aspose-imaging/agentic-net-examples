// HOW-TO: Convert SVG to BMP at 300 DPI Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");
            string inputPath = Path.Combine(inputDirectory, "input.svg");
            string outputPath = Path.Combine(outputDirectory, "output.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                BmpOptions bmpOptions = new BmpOptions
                {
                    ResolutionSettings = new Aspose.Imaging.ResolutionSetting(300, 300),
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = image.Width,
                        PageHeight = image.Height,
                        BackgroundColor = Aspose.Imaging.Color.White
                    }
                };
                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to generate high‑resolution bitmap thumbnails from vector SVG logos for print‑ready PDFs using Aspose.Imaging.
 * 2. When a desktop C# application must rasterize user‑uploaded SVG icons into BMP files for legacy Windows GDI rendering.
 * 3. When an automated report generator converts SVG charts to 300 DPI BMP images to meet corporate printing standards.
 * 4. When a migration script transforms SVG assets into BMP format with specific DPI to ensure consistent sizing on low‑resolution displays.
 * 5. When a batch processing tool prepares BMP images from SVG diagrams for inclusion in a medical imaging system that only accepts BMP at 300 DPI.
 */
