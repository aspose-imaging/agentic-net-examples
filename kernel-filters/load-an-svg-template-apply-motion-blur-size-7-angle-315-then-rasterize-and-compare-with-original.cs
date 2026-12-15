// HOW-TO: Apply Motion Blur to Rasterized SVG and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string svgPath = "input.svg";
            string originalPngPath = "output\\original.png";
            string blurredPngPath = "output\\blurred.png";

            if (!File.Exists(svgPath))
            {
                Console.Error.WriteLine($"File not found: {svgPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(originalPngPath));
            Directory.CreateDirectory(Path.GetDirectoryName(blurredPngPath));

            // Load SVG and rasterize to original PNG
            using (Image svgImage = Image.Load(svgPath))
            {
                var rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = svgImage.Width,
                    PageHeight = svgImage.Height,
                    BackgroundColor = Color.White
                };

                using (var pngOptions = new PngOptions())
                {
                    pngOptions.VectorRasterizationOptions = rasterOptions;
                    svgImage.Save(originalPngPath, pngOptions);
                }
            }

            // Load rasterized original image
            using (RasterImage originalRaster = (RasterImage)Image.Load(originalPngPath))
            {
                // Create motion blur kernel (size 7, angle 315)
                double[,] kernel = ConvolutionFilter.GetBlurMotion(7, 315);
                var motionBlurOptions = new ConvolutionFilterOptions(kernel);

                // Apply motion blur
                originalRaster.Filter(originalRaster.Bounds, motionBlurOptions);

                // Save blurred image
                using (var pngOptions = new PngOptions())
                {
                    originalRaster.Save(blurredPngPath, pngOptions);
                }
            }

            // Compare original and blurred images
            using (RasterImage originalRaster = (RasterImage)Image.Load(originalPngPath))
            using (RasterImage blurredRaster = (RasterImage)Image.Load(blurredPngPath))
            {
                if (originalRaster.Width != blurredRaster.Width || originalRaster.Height != blurredRaster.Height)
                {
                    Console.WriteLine("Images have different dimensions; cannot compare.");
                    return;
                }

                int[] originalPixels = originalRaster.LoadArgb32Pixels(new Rectangle(0, 0, originalRaster.Width, originalRaster.Height));
                int[] blurredPixels = blurredRaster.LoadArgb32Pixels(new Rectangle(0, 0, blurredRaster.Width, blurredRaster.Height));

                int diffCount = 0;
                for (int i = 0; i < originalPixels.Length; i++)
                {
                    if (originalPixels[i] != blurredPixels[i])
                        diffCount++;
                }

                Console.WriteLine($"Total differing pixels: {diffCount}");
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
 * 1. When you need to generate a blurred version of a vector logo for a website banner, you can rasterize the SVG and apply a motion blur filter before saving it as PNG.
 * 2. When creating animated UI icons, you might rasterize an SVG asset and add a directional motion blur to simulate movement, then export the result as a PNG for use in the app.
 * 3. When preparing training data for a computer‑vision model, you can convert SVG diagrams to PNG and apply a consistent motion blur to augment the dataset.
 * 4. When performing visual regression testing, you can rasterize the original SVG, apply a motion blur effect, and compare the blurred PNG with the unblurred version to detect rendering differences.
 * 5. When producing print‑ready mockups that require a softened background, you can rasterize an SVG illustration, apply a 315‑degree motion blur, and save the output as a high‑quality PNG.
 */
