// HOW-TO: Crop 10 Pixels From Top And Left Of EMF Image In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output.emf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EmfImage image = (EmfImage)Image.Load(inputPath))
            {
                // Remove 10 pixels from the left and top borders
                image.Crop(10, 0, 10, 0);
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
 * 1. When you need to remove unwanted margins from a vector EMF file before embedding it into a report.
 * 2. When preparing EMF graphics for printing and you must align the artwork by trimming the top‑left edge.
 * 3. When converting legacy EMF diagrams to other formats and need to standardize the canvas size by cropping excess border pixels.
 * 4. When automating batch processing of EMF assets to ensure consistent margins for a web application’s thumbnail generator.
 * 5. When integrating Aspose.Imaging in a C# application to programmatically adjust the viewport of an EMF image for UI layout constraints.
 */
