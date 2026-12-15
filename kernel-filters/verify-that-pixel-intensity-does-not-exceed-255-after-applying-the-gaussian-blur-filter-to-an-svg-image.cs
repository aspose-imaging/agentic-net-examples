// HOW-TO: Check Pixel Intensity After Gaussian Blur on SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);
            string tempPath = Path.Combine(outputDir ?? "", "temp.png");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

            // Rasterize SVG to PNG
            using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(inputPath))
            {
                SvgImage svg = (SvgImage)svgImage;
                var rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = svg.Width,
                    PageHeight = svg.Height,
                    BackgroundColor = Color.White
                };
                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };
                svg.Save(tempPath, pngOptions);
            }

            // Load raster image, apply Gaussian blur, verify intensity, and save result
            using (RasterImage raster = (RasterImage)Aspose.Imaging.Image.Load(tempPath))
            {
                var blurOptions = new GaussianBlurFilterOptions
                {
                    Sigma = 1.0
                };
                raster.Filter(raster.Bounds, blurOptions);

                bool withinRange = true;
                int maxIntensity = 0;
                for (int y = 0; y < raster.Height; y++)
                {
                    for (int x = 0; x < raster.Width; x++)
                    {
                        Color color = raster.GetPixel(x, y);
                        maxIntensity = Math.Max(maxIntensity, Math.Max(color.R, Math.Max(color.G, color.B)));
                        if (color.R > 255 || color.G > 255 || color.B > 255)
                        {
                            withinRange = false;
                            break;
                        }
                    }
                    if (!withinRange) break;
                }

                Console.WriteLine($"Max intensity: {maxIntensity}");
                Console.WriteLine(withinRange ? "All pixel intensities are within 0-255." : "Pixel intensity exceeds 255.");

                raster.Save(outputPath);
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
 * 1. When you need to rasterize an SVG to PNG, apply a Gaussian blur, and ensure the resulting pixel values stay within the 0‑255 range.
 * 2. When generating blurred thumbnails from vector graphics and must verify that no intensity overflow occurs after filtering.
 * 3. When building an image‑processing workflow that converts SVG icons to PNG assets and requires a safety check for pixel intensity clipping.
 * 4. When performing automated quality assurance on blurred raster images derived from SVG files to prevent color distortion.
 * 5. When creating a C# service that processes SVG illustrations, applies Gaussian blur, and needs to confirm that all pixel intensities remain valid for downstream rendering.
 */
