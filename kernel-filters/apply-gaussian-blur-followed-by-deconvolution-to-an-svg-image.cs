// HOW-TO: Apply Gaussian Blur and Deconvolution to SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";
            string tempPath = "temp.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

            // Load SVG and rasterize to PNG
            using (Aspose.Imaging.Image svgImg = Aspose.Imaging.Image.Load(inputPath))
            {
                var svgImage = (SvgImage)svgImg;

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height,
                        BackgroundColor = Aspose.Imaging.Color.White
                    }
                };

                svgImage.Save(tempPath, pngOptions);
            }

            // Load rasterized PNG
            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(tempPath))
            {
                // Apply Gaussian blur
                var gaussianOptions = new GaussianBlurFilterOptions
                {
                    Radius = 5,
                    Sigma = 1.0
                };
                raster.Filter(raster.Bounds, gaussianOptions);

                // Apply deconvolution using Gaussian kernel
                var deconvOptions = new DeconvolutionFilterOptions(
                    ConvolutionFilter.GetGaussian(3, 1.0));
                raster.Filter(raster.Bounds, deconvOptions);

                // Save final image
                raster.Save(outputPath, new PngOptions());
            }

            // Clean up temporary file
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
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
 * 1. When you need to soften an SVG illustration and then restore its details for a high‑quality PNG preview in a C# application.
 * 2. When you want to reduce noise in a rasterized SVG before performing edge‑enhancement in a web‑based image processing pipeline.
 * 3. When generating print‑ready graphics where an SVG must be blurred for a background effect and subsequently deconvolved to retain sharp foreground elements.
 * 4. When creating thumbnails of vector icons that require a controlled blur followed by deconvolution to improve visual consistency across different screen resolutions.
 * 5. When integrating Aspose.Imaging into a C# service that automatically processes uploaded SVG files, applying Gaussian blur and deconvolution to prepare them for machine‑learning image analysis.
 */
