// HOW-TO: Batch Increase BMP Brightness by 10 Percent and Convert to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg.Graphics;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.bmp");

            foreach (var inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".svg");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = (RasterImage)image;
                    if (!raster.IsCached) raster.CacheData();

                    // Increase brightness by approximately 10%
                    raster.AdjustBrightness(26);

                    using (SvgOptions svgOptions = new SvgOptions())
                    {
                        VectorRasterizationOptions vOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.White,
                            PageWidth = raster.Width,
                            PageHeight = raster.Height
                        };
                        svgOptions.VectorRasterizationOptions = vOptions;

                        raster.Save(outputPath, svgOptions);
                    }
                }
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
 * 1. When you need to automatically brighten a collection of legacy BMP graphics before converting them to scalable SVG for web display.
 * 2. When a desktop application must prepare product catalog images by enhancing their brightness and saving them as vector SVG files for high‑resolution printing.
 * 3. When a migration script processes scanned BMP assets, applies a uniform brightness boost, and outputs SVG to reduce file size and enable responsive design.
 * 4. When an automated build pipeline needs to transform BMP UI icons, increase their visibility, and generate SVG versions for cross‑platform mobile apps.
 * 5. When a reporting tool generates charts as BMP, requires a slight brightness adjustment for better readability, and then converts them to SVG for embedding in PDF reports.
 */
