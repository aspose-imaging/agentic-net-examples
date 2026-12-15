// HOW-TO: Rotate CMX Vector 90 Degrees Clockwise And Save As EMF In C# (Aspose.Imaging for .NET)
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
        const string inputPath = "input.cmx";
        const string outputPath = "output\\rotated.emf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                image.Save(outputPath, new EmfOptions());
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
 * 1. When a developer needs to convert legacy CMX drawings into EMF for use in Windows applications after rotating them to match page orientation.
 * 2. When an automated report generator must rotate vector graphics by 90 degrees before embedding them in a Word document that only supports EMF.
 * 3. When a batch processing tool has to reorient CAD symbols stored as CMX files and export them as scalable EMF images for printing.
 * 4. When a migration script updates old CMX assets to modern EMF format while correcting their orientation for correct display in .NET UI components.
 * 5. When a GIS system imports CMX map symbols, rotates them to align with north, and saves them as EMF for integration with other Microsoft Office tools.
 */
