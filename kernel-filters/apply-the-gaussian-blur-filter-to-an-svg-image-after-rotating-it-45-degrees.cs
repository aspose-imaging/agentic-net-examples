// HOW-TO: Rotate SVG 45 Degrees and Apply Gaussian Blur in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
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

        try
        {
            // Load SVG, rotate, and rasterize to temporary PNG
            using (Image svgImage = Image.Load(inputPath))
            {
                svgImage.Rotate(45f);
                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions()
                };
                svgImage.Save(tempPath, pngOptions);
            }

            // Load rasterized image, apply Gaussian blur, and save final output
            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(1, 1.0);
                raster.Filter(raster.Bounds, blurOptions);
                raster.Save(outputPath);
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
 * 1. When you need to display a rotated vector logo with a soft blur effect on a web page, you can convert the SVG to a blurred PNG using Aspose.Imaging in C#.
 * 2. When generating thumbnails for a photo gallery where the original SVG icons must be tilted and softened, this code automates the rotation and Gaussian blur before saving as PNG.
 * 3. When preparing assets for a mobile app that requires rasterized images with a specific orientation and blur for UI backgrounds, the example shows how to rotate an SVG 45° and apply a blur filter in C#.
 * 4. When creating print‑ready graphics that need a subtle blur after rotating vector illustrations, the snippet demonstrates rasterizing the SVG and applying a Gaussian blur with Aspose.Imaging.
 * 5. When building an automated pipeline that processes SVG diagrams, rotates them for better layout, and adds a blur to hide sensitive details before exporting to PNG, this code provides the necessary steps.
 */
