// HOW-TO: Scale CMX Drawing by Two Times and Export to PNG in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;

                image.Resize(newWidth, newHeight);

                var pngOptions = new PngOptions();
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
 * 1. When you need to double the size of a CMX vector drawing for high‑resolution printing while keeping line weights proportional, this code resizes and saves it as PNG.
 * 2. When converting legacy CorelDRAW CMX files to web‑friendly PNG images with a uniform 2× scale for responsive UI layouts, the snippet handles the transformation.
 * 3. When preparing technical schematics stored in CMX format for inclusion in a PowerPoint slide that requires larger dimensions, the code enlarges the drawing and outputs a PNG.
 * 4. When a CAD application must generate a zoomed‑in preview of a CMX diagram without distorting line thickness, this example performs the scaling and export.
 * 5. When automating batch processing of CMX assets to create double‑sized PNG thumbnails for a digital asset management system, the provided routine can be integrated into a C# workflow.
 */
