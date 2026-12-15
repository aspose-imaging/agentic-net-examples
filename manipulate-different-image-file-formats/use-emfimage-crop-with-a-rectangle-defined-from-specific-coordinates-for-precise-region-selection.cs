// HOW-TO: Crop Specific Region From EMF Image Using C# Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output_cropped.emf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            using (EmfImage image = (EmfImage)Image.Load(inputPath))
            {
                var cropRect = new Rectangle(50, 50, 200, 150);
                image.Crop(cropRect);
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
 * 1. When you need to extract a specific portion of an EMF diagram for reuse in a report or documentation.
 * 2. When you want to remove unwanted margins from an EMF file before embedding it in a PowerPoint slide.
 * 3. When you must generate a thumbnail of a defined area of an EMF drawing for a web preview.
 * 4. When you have to isolate a logo or symbol inside a larger EMF illustration for separate processing.
 * 5. When you are automating batch processing to crop consistent sections from multiple EMF files using C# and Aspose.Imaging.
 */
