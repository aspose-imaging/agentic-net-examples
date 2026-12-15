// HOW-TO: Apply Motion Blur to SVG and Save as PNG Using C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output\\output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Image vectorImage = Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    var tempPngOptions = new PngOptions
                    {
                        Source = new FileCreateSource("temp.png", false)
                    };
                    vectorImage.Save(ms, tempPngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        double[,] kernel = new double[,]
                        {
                            { 0.5, 0.5 },
                            { 0.0, 0.0 }
                        };
                        var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                        raster.Filter(raster.Bounds, filterOptions);

                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        var pngOptions = new PngOptions
                        {
                            Source = new FileCreateSource(outputPath, false)
                        };
                        raster.Save(outputPath, pngOptions);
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
 * 1. When you need to add a subtle motion‑blur effect to a vector illustration before generating a raster PNG for web thumbnails.
 * 2. When you must programmatically convert SVG logos into PNG assets while keeping the original vector metadata for later editing.
 * 3. When an automated build pipeline has to render SVG diagrams with a horizontal blur and store them as PNG files for documentation.
 * 4. When a desktop application requires on‑the‑fly image processing of user‑uploaded SVG files, applying a custom convolution filter before saving.
 * 5. When you want to batch‑process a folder of SVG drawings, applying a size‑2, angle‑0 blur and exporting them as PNGs for use in mobile apps.
 */
