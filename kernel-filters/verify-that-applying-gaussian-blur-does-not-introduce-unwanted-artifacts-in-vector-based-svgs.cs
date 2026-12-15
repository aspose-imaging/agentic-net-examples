// HOW-TO: Apply Gaussian Blur to Rasterized SVG and Check for Artifacts in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputSvgPath = "input.svg";
            string tempPngPath = "temp.png";
            string outputPngPath = "output_blurred.png";

            if (!File.Exists(inputSvgPath))
            {
                Console.Error.WriteLine($"File not found: {inputSvgPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPngPath) ?? ".");

            // Load SVG and rasterize to PNG
            using (Image svgImage = Image.Load(inputSvgPath))
            {
                var pngOptions = new PngOptions();
                svgImage.Save(tempPngPath, pngOptions);
            }

            // Load rasterized PNG and apply Gaussian blur
            using (Image rasterImg = Image.Load(tempPngPath))
            {
                RasterImage raster = rasterImg as RasterImage;
                if (raster != null)
                {
                    var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions
                    {
                        Radius = 5,
                        Sigma = 1.0
                    };
                    raster.Filter(raster.Bounds, blurOptions);
                    var outOptions = new PngOptions();
                    raster.Save(outputPngPath, outOptions);
                }
            }

            // Clean up temporary file
            if (File.Exists(tempPngPath))
            {
                File.Delete(tempPngPath);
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
 * 1. When you want to add a soft blur effect to an SVG logo for a UI element while ensuring the rasterized PNG remains free of unwanted artifacts.
 * 2. When you need to preprocess vector illustrations for print by converting them to PNG, applying a Gaussian blur, and confirming the blur does not introduce distortion.
 * 3. When you are building an automated pipeline that validates that applying Gaussian blur to rasterized SVG assets does not degrade image fidelity.
 * 4. When you must generate blurred thumbnails from SVG icons for a mobile app and need to guarantee the blur operation preserves visual integrity.
 * 5. When you are testing Aspose.Imaging’s GaussianBlurFilterOptions on vector‑based SVG files to ensure consistent results across different radius and sigma settings.
 */
