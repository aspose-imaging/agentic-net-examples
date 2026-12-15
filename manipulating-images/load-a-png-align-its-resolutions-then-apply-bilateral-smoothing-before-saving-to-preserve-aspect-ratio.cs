// HOW-TO: Align PNG Resolution and Apply Bilateral Smoothing in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Align horizontal and vertical resolutions
                image.HorizontalResolution = image.VerticalResolution;

                // Apply bilateral smoothing filter
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.BilateralSmoothingFilterOptions();
                image.Filter(image.Bounds, filterOptions);

                // Save the image as PNG
                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to standardize the DPI of a PNG so that its horizontal and vertical resolutions match before further processing or printing.
 * 2. When you want to reduce noise in a PNG image while preserving edges by applying a bilateral smoothing filter in a .NET application.
 * 3. When you must prepare PNG assets for a responsive web layout and need both resolution alignment and subtle smoothing to improve visual quality.
 * 4. When converting scanned PNG files into a consistent format for archival, ensuring uniform resolution and applying noise reduction to maintain clarity.
 * 5. When building an automated image pipeline that loads PNGs, equalizes their resolution, applies edge‑preserving smoothing, and saves the result back to PNG.
 */
