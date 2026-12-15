// HOW-TO: Apply Gauss Wiener Filter to Rasterized SVG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.svg";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Rasterize vector image to a temporary PNG
            string tempPngPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".png");
            using (Image vectorImage = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                vectorImage.Save(tempPngPath, pngOptions);
            }

            // Apply Gauss-Wiener filter with default parameters
            using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
            {
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussWienerFilterOptions());
                var outOptions = new PngOptions();
                raster.Save(outputPath, outOptions);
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
 * 1. When a developer needs to convert an SVG logo to a PNG for a website but the conversion introduces blur, they can use this code to rasterize the vector and apply a Gauss‑Wiener filter to sharpen the result.
 * 2. When preparing vector‑based illustrations for print, the code helps reduce soft edges caused by rasterization by filtering the PNG before sending it to the press.
 * 3. When generating thumbnails from SVG icons for a mobile app, applying the Gauss‑Wiener filter ensures the small PNGs remain crisp despite the down‑sampling process.
 * 4. When an automated pipeline converts user‑uploaded SVG diagrams to PNG for PDF reports, the filter removes conversion blur, improving readability of lines and text.
 * 5. When performing OCR on rasterized vector diagrams, the code cleans up blur introduced during SVG‑to‑PNG conversion, leading to higher character recognition accuracy.
 */
