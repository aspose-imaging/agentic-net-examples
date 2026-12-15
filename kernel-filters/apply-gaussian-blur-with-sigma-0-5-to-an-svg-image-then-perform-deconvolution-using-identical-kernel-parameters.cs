// HOW-TO: Apply Gaussian Blur and Deconvolution to SVG and Export PNG in C# (Aspose.Imaging for .NET)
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath) ?? ".");

            // Rasterize SVG to PNG
            using (Image svgImage = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = 800,
                        PageHeight = 600,
                        BackgroundColor = Color.White
                    }
                };
                svgImage.Save(tempPath, pngOptions);
            }

            // Load rasterized image and apply filters
            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                double[,] kernel = ConvolutionFilter.GetGaussian(3, 0.5);
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel));
                raster.Filter(raster.Bounds, new DeconvolutionFilterOptions(kernel));
                raster.Save(outputPath, new PngOptions());
            }

            // Cleanup temporary file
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
 * 1. When you need to soften an SVG graphic with a slight blur before sharpening it for a web thumbnail.
 * 2. When you must convert vector artwork to a raster PNG while applying a Gaussian filter and then restore details using deconvolution.
 * 3. When processing scanned SVG diagrams that require noise reduction followed by edge enhancement in a C# backend service.
 * 4. When generating print‑ready PNGs from SVG logos and want to control blur and deblur parameters programmatically.
 * 5. When building an automated image pipeline that rasterizes SVGs, applies a 0.5 sigma blur, and then reverses it to improve visual quality.
 */
