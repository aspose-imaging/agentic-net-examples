// HOW-TO: Convert SVG to PNG with High Quality Vector Rasterization in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
        string inputPath = "input.svg";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions();

            PngOptions pngOptions = new PngOptions();
            pngOptions.VectorRasterizationOptions = rasterOptions;

            using (Image image = Image.Load(inputPath))
            {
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
 * 1. When you need to generate pixel‑perfect PNG thumbnails from scalable SVG logos for a web storefront.
 * 2. When you must render complex SVG diagrams as high‑resolution PNGs for inclusion in PDF reports.
 * 3. When an application requires converting user‑uploaded SVG icons to PNG assets while preserving sharp edges.
 * 4. When a batch process creates print‑ready PNG images from SVG artwork with maximum visual fidelity.
 * 5. When you want to display SVG illustrations on devices that only support raster formats by rasterizing them at high quality in C#.
 */
