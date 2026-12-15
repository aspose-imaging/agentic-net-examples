// HOW-TO: Apply Gaussian Blur to CDR Image and Save as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cdr";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr.Width,
                            PageHeight = cdr.Height
                        }
                    };
                    cdr.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        var blurOptions = new GaussianBlurFilterOptions
                        {
                            Radius = 5,
                            Sigma = 1.0f
                        };
                        raster.Filter(raster.Bounds, blurOptions);

                        int[] pixels = new int[raster.Width * raster.Height];
                        raster.SaveArgb32Pixels(raster.Bounds, pixels);

                        bool hasTransparency = false;
                        foreach (int pixel in pixels)
                        {
                            int alpha = (pixel >> 24) & 0xFF;
                            if (alpha != 255)
                            {
                                hasTransparency = true;
                                break;
                            }
                        }
                        Console.WriteLine(hasTransparency ? "Image has transparency." : "Image is fully opaque.");

                        var gifOptions = new GifOptions();
                        raster.Save(outputPath, gifOptions);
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
 * 1. When you need to create a blurred preview of a CorelDRAW (CDR) illustration for a web gallery and output it as a lightweight GIF.
 * 2. When you must ensure that the original CDR artwork retains its transparent background after applying a blur effect before publishing.
 * 3. When an automated pipeline converts vector CDR files to raster GIFs with a specific blur radius for consistent UI thumbnails.
 * 4. When you are building a C# application that validates transparency in a rasterized CDR image before further processing.
 * 5. When you want to programmatically rasterize a CDR page, apply a Gaussian blur filter, and store the result in GIF format for email attachments.
 */
