// HOW-TO: Apply Gaussian Blur to SVG Image Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string tempPath = "temp\\temp.png";
            string outputPath = "output\\blurred.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load SVG and rasterize to PNG
            using (Image image = Image.Load(inputPath))
            {
                var svgImage = (SvgImage)image;
                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height,
                        BackgroundColor = Color.White
                    }
                };
                svgImage.Save(tempPath, pngOptions);
            }

            // Load rasterized image
            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                // Create Gaussian blur kernel 11x11 with sigma 4.5
                int size = 11;
                double sigma = 4.5;
                int half = size / 2;
                double[,] kernel = new double[size, size];
                double sum = 0.0;
                double twoSigmaSq = 2 * sigma * sigma;

                for (int y = -half; y <= half; y++)
                {
                    for (int x = -half; x <= half; x++)
                    {
                        double value = Math.Exp(-(x * x + y * y) / twoSigmaSq);
                        kernel[y + half, x + half] = value;
                        sum += value;
                    }
                }

                // Normalize kernel
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        kernel[y, x] /= sum;
                    }
                }

                // Apply convolution filter
                var filterOptions = new ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                // Save blurred image
                raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to soften vector graphics and generate a blurred PNG thumbnail from an SVG file.
 * 2. When you want to create a blurred background effect for a logo by rasterizing the SVG and applying a Gaussian filter.
 * 3. When you must preprocess SVG artwork with a custom blur before feeding it into OCR or computer‑vision pipelines.
 * 4. When you are generating print mockups and require a PNG preview of an SVG with a specific 11×11 Gaussian blur (sigma 4.5).
 * 5. When you are automating batch processing of SVG assets to apply a consistent Gaussian blur for UI design consistency.
 */
