// HOW-TO: Batch Convert BMP to SVG with Median Filter and Resize in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "Input";
            string outputDir = "Output";

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDir);

            string[] bmpFiles = Directory.GetFiles(inputDir, "*.bmp");

            foreach (string inputPath in bmpFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileNameWithoutExt + ".svg");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    var medianOptions = new MedianFilterOptions(3);
                    image.Filter(image.Bounds, medianOptions);
                    image.Resize(300, 300);
                    var svgOptions = new SvgOptions();
                    image.Save(outputPath, svgOptions);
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
 * 1. When you need to clean up noisy BMP scans, shrink them to a uniform thumbnail size, and store them as scalable SVG files for a web gallery.
 * 2. When a legacy application outputs BMP images that must be pre‑processed with a median filter and resized before being embedded in vector‑based reports.
 * 3. When you are automating the migration of a large collection of BMP assets to SVG while applying noise reduction and standardizing dimensions for responsive design.
 * 4. When you want to generate lightweight SVG icons from batch BMP screenshots, applying a median filter to improve visual quality and resizing them to 300 × 300 pixels.
 * 5. When a CI pipeline requires converting multiple BMP files to SVG with consistent size and noise reduction using Aspose.Imaging in C#.
 */
