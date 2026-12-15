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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";
            string tempPngPath = "temp.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath) ?? ".");

            using (Image vectorImage = Image.Load(inputPath))
            {
                vectorImage.Save(tempPngPath, new PngOptions());
            }

            using (RasterImage rasterImage = (RasterImage)Image.Load(tempPngPath))
            {
                rasterImage.Filter(rasterImage.Bounds, new GaussWienerFilterOptions(5, 1.0));
                rasterImage.Save(outputPath, new PngOptions());
            }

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
 * 1. When a developer needs to remove slight blur from a PNG that was created by rasterizing an SVG file.
 * 2. When a .NET application must improve the sharpness of vector graphics after converting them to raster format for UI rendering.
 * 3. When you have to batch‑convert multiple SVG assets to PNG and apply a custom Gauss‑Wiener filter to ensure consistent image quality for web pages.
 * 4. When preprocessing images for a computer‑vision pipeline, you may rasterize SVG diagrams to PNG and de‑blur them with a Gauss‑Wiener filter before analysis.
 * 5. When generating thumbnail previews of SVG icons in C#, you can rasterize them to PNG, apply a strength‑adjustable Gauss‑Wiener filter, and save the result automatically.
 */
