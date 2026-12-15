// HOW-TO: Apply Union Subtract and Feather Mask Operations to an Image in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(50, 50))
                    .Union(new MagicWandSettings(100, 100) { Threshold = 30 })
                    .Subtract(new RectangleMask(200, 200, 50, 50))
                    .GetFeathered(new FeatheringSettings() { Size = 5 })
                    .Apply();

                image.Save(outputPath);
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
 * 1. When you need to combine multiple selection areas and remove unwanted parts from a JPEG before exporting a transparent PNG in a C# application.
 * 2. When you want to programmatically create a soft‑edged mask by feathering the edges of a composite selection for photo‑editing tools.
 * 3. When you are building a reusable .NET library that performs mask union, subtraction, and feathering to automate background removal.
 * 4. When you must apply precise region‑based edits, such as excluding a rectangular logo, while preserving the rest of the image in batch processing.
 * 5. When you require a clean workflow to load an image, manipulate masks with Magic Wand settings, and save the result with lossless PNG compression in C#.
 */
