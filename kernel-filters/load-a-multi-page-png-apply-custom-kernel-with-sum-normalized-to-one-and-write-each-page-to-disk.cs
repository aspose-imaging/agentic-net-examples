// HOW-TO: Apply Custom Blur Kernel to Each Page of a Multi‑Page PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    double[,] blurKernel = new double[,]
                    {
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 },
                        { 0.04, 0.04, 0.04, 0.04, 0.04 }
                    };

                    int pageIndex = 0;
                    foreach (Image page in multipage.Pages)
                    {
                        using (RasterImage raster = (RasterImage)page)
                        {
                            raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(blurKernel));

                            string outputPath = Path.Combine(outputDir, $"page_{pageIndex}.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                            PngOptions options = new PngOptions();
                            raster.Save(outputPath, options);
                        }
                        pageIndex++;
                    }
                }
                else
                {
                    Console.Error.WriteLine("Input image is not a multi-page image.");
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
 * 1. When you need to batch‑process a multi‑page PNG (such as a scanned document saved as PNG) and apply a uniform blur to every page before saving them individually.
 * 2. When you want to extract each frame of an animated PNG, apply a custom convolution filter, and store the filtered frames as separate PNG files.
 * 3. When a document‑management system requires pre‑processing of each page of a multi‑page image with a normalized kernel to reduce noise before archival.
 * 4. When generating thumbnails for each page of a large PNG sprite sheet by applying a blur filter and exporting the results as individual images.
 * 5. When performing server‑side image preprocessing for a web service that receives multi‑page PNG uploads and must apply a custom filter to each page for consistent visual styling.
 */
