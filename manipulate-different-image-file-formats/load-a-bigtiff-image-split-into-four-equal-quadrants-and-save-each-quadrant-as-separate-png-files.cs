// HOW-TO: Split a BigTIFF Image into Four PNG Quadrants in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.BigTiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = "Output";
            string outputPath1 = Path.Combine(outputDir, "quadrant1.png");
            string outputPath2 = Path.Combine(outputDir, "quadrant2.png");
            string outputPath3 = Path.Combine(outputDir, "quadrant3.png");
            string outputPath4 = Path.Combine(outputDir, "quadrant4.png");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath1));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath2));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath3));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath4));

            using (var image = Aspose.Imaging.Image.Load(inputPath) as Aspose.Imaging.FileFormats.BigTiff.BigTiffImage)
            {
                if (image == null)
                {
                    Console.Error.WriteLine("Failed to load BigTIFF image.");
                    return;
                }

                int width = image.Width;
                int height = image.Height;
                int halfW = width / 2;
                int halfH = height / 2;

                var rect1 = new Aspose.Imaging.Rectangle(0, 0, halfW, halfH);
                var rect2 = new Aspose.Imaging.Rectangle(halfW, 0, width - halfW, halfH);
                var rect3 = new Aspose.Imaging.Rectangle(0, halfH, halfW, height - halfH);
                var rect4 = new Aspose.Imaging.Rectangle(halfW, halfH, width - halfW, height - halfH);

                var pngOptions = new PngOptions();

                image.Save(outputPath1, pngOptions, rect1);
                image.Save(outputPath2, pngOptions, rect2);
                image.Save(outputPath3, pngOptions, rect3);
                image.Save(outputPath4, pngOptions, rect4);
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
 * 1. When processing high‑resolution satellite or GIS BigTIFF files, you may need to break the image into smaller PNG tiles for faster web map rendering.
 * 2. When a medical imaging application must display portions of a large pathology slide, splitting the BigTIFF into quadrants lets each section be loaded as a lightweight PNG.
 * 3. When creating printable posters from a massive scanned artwork, dividing the source BigTIFF into four PNG pieces simplifies layout and printing workflows.
 * 4. When generating thumbnails for a large scientific dataset, extracting quadrants as PNGs provides preview images without loading the entire BigTIFF into memory.
 * 5. When integrating a legacy system that only accepts PNG input, converting each quadrant of a BigTIFF ensures compatibility while preserving image detail.
 */
