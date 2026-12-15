// HOW-TO: Apply Sharpen Filter to Multiple Drawings and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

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

            string[] files = Directory.GetFiles(inputDirectory);
            foreach (var filePath in files)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue;
                }

                using (Image image = Image.Load(filePath))
                {
                    RasterImage raster = image as RasterImage;
                    if (raster == null)
                    {
                        Console.Error.WriteLine($"Skipping non-raster image: {filePath}");
                        continue;
                    }

                    var kernel = ConvolutionFilter.Sharpen3x3;
                    var filterOptions = new ConvolutionFilterOptions(kernel);
                    raster.Filter(raster.Bounds, filterOptions);

                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    string outputPath = Path.Combine(outputDirectory, fileName + ".png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var pngOptions = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to batch‑process a folder of CAD or SVG drawings, sharpen each image, and output high‑quality PNGs for web preview.
 * 2. When you want to improve the visual clarity of scanned engineering sketches before embedding them in a PDF report.
 * 3. When an application must automatically enhance user‑uploaded diagram files and store them as PNG thumbnails for a gallery.
 * 4. When a server‑side service has to iterate over incoming vector‑based artwork, apply a 3×3 sharpening convolution, and deliver raster PNGs to downstream systems.
 * 5. When you are building a migration tool that converts legacy drawing formats to PNG while preserving as much detail as possible through sharpening.
 */
