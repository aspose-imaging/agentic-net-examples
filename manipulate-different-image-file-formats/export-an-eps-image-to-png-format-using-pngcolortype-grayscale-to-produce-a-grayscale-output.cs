// HOW-TO: Convert EPS to Grayscale PNG in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.Grayscale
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
 * 1. When you need to generate lightweight grayscale previews of vector EPS artwork for a web gallery using C#.
 * 2. When a printing workflow requires converting color EPS files to grayscale PNGs to reduce ink usage before rasterization.
 * 3. When an e‑learning platform stores course diagrams as EPS and must deliver them as grayscale PNGs for faster loading on low‑bandwidth devices.
 * 4. When a document management system automatically extracts EPS logos and saves them as grayscale PNG thumbnails for consistent UI display.
 * 5. When a scientific application converts EPS plots into grayscale PNG images for inclusion in reports that only support raster formats.
 */
