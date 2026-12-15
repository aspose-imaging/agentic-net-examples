// HOW-TO: Apply Custom Convolution Kernel to Each Page of a Multipage SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
            string inputPath = "input.svg";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                if (image is Aspose.Imaging.IMultipageImage multipageImage)
                {
                    for (int i = 0; i < multipageImage.PageCount; i++)
                    {
                        Aspose.Imaging.Image page = multipageImage.Pages[i];

                        // Rasterize SVG page to PNG in memory
                        PngOptions pngOptions = new PngOptions
                        {
                            VectorRasterizationOptions = new SvgRasterizationOptions
                            {
                                PageWidth = page.Width,
                                PageHeight = page.Height,
                                BackgroundColor = Aspose.Imaging.Color.White
                            }
                        };

                        string tempPngPath = Path.Combine(outputDir, $"temp_page_{i + 1}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));
                        page.Save(tempPngPath, pngOptions);

                        using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(tempPngPath))
                        {
                            double[,] kernel = new double[,]
                            {
                                { 0, -1, 0 },
                                { -1, 5, -1 },
                                { 0, -1, 0 }
                            };

                            var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                            raster.Filter(raster.Bounds, filterOptions);

                            string outPath = Path.Combine(outputDir, $"page_{i + 1}.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                            raster.Save(outPath);
                        }

                        // Clean up temporary file
                        if (File.Exists(tempPngPath))
                        {
                            File.Delete(tempPngPath);
                        }

                        page.Dispose();
                    }
                }
                else
                {
                    Console.Error.WriteLine("The loaded image does not support multiple pages.");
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
 * 1. When you need to sharpen or enhance every page of a multi‑page SVG diagram before converting it to PNG for web publishing.
 * 2. When you must batch‑process vector illustrations stored in a single SVG file, applying a custom filter to each page for consistent visual style.
 * 3. When an application generates reports as multi‑page SVGs and you want to apply edge‑detection to each page prior to embedding them in PDFs.
 * 4. When you are building a C# tool that converts multi‑page SVG assets into raster images while applying a custom convolution for noise reduction.
 * 5. When you need to programmatically rasterize each page of a complex SVG and apply a user‑defined kernel to prepare the images for machine‑learning preprocessing.
 */
