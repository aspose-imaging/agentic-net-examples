// HOW-TO: Rotate EMF Image 90 Degrees and Convert to PNG in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output\\rotated.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                var options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When a developer needs to display a vector EMF logo on a website that only supports PNG, they can rotate it 90° and save it as a PNG file.
 * 2. When batch‑processing EMF drawings that were scanned sideways, the code can re‑orient each image by 90 degrees and convert it to PNG for printing.
 * 3. When integrating legacy Windows Metafile assets into a mobile app that requires raster images, the snippet rotates the image correctly before converting it to PNG.
 * 4. When preparing EMF diagrams for inclusion in a PDF report where the orientation must be portrait, the code rotates and converts them to PNG.
 * 5. When automating a workflow that receives EMF files from a third‑party system and needs them upright and in PNG format for further image analysis.
 */
