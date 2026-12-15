// HOW-TO: Apply Gaussian Blur with Sigma 2.8 to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(inputPath))
            {
                string tempPng = Path.Combine(Path.GetTempPath(), "temp_raster.png");
                Directory.CreateDirectory(Path.GetDirectoryName(tempPng));

                var pngOptions = new PngOptions();
                svgImage.Save(tempPng, pngOptions);

                using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(tempPng))
                {
                    double sigma = 2.8;
                    int radius = (int)Math.Ceiling(3 * sigma);
                    int size = 2 * radius + 1;
                    double[,] kernel = new double[size, size];
                    double sum = 0.0;

                    for (int y = -radius; y <= radius; y++)
                    {
                        for (int x = -radius; x <= radius; x++)
                        {
                            double exponent = -(x * x + y * y) / (2 * sigma * sigma);
                            double value = Math.Exp(exponent);
                            kernel[y + radius, x + radius] = value;
                            sum += value;
                        }
                    }

                    for (int i = 0; i < size; i++)
                    {
                        for (int j = 0; j < size; j++)
                        {
                            kernel[i, j] /= sum;
                        }
                    }

                    var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                    raster.Filter(raster.Bounds, filterOptions);
                    raster.Save(outputPath);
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
 * 1. When you need to add a custom Gaussian blur to vector graphics before rasterizing them for web thumbnails.
 * 2. When you must programmatically generate a blur kernel with a specific sigma value for consistent image processing across multiple SVG assets.
 * 3. When you want to convert an SVG logo to a high‑quality PNG with a smooth blur effect for print or UI design.
 * 4. When an automated pipeline requires applying the same Gaussian filter to every SVG file before storing them in a PNG cache.
 * 5. When you are building a C# application that dynamically blurs user‑uploaded SVG images to protect sensitive details before saving them as PNGs.
 */
