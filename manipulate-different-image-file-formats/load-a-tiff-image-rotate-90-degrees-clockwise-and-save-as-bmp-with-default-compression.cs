// HOW-TO: Rotate TIFF Image 90 Degrees Clockwise and Save as BMP in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.tif";
            string outputPath = "output\\rotated.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                BmpOptions options = new BmpOptions();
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
 * 1. When a developer needs to convert scanned TIFF documents into BMP format while rotating them for correct portrait orientation in a .NET application.
 * 2. When an imaging workflow requires batch processing of multi‑page TIFF files, rotating each page 90° clockwise before saving as BMP for legacy systems that only accept BMP.
 * 3. When a C# program must prepare TIFF graphics for inclusion in a Windows desktop UI that expects BMP images with standard compression.
 * 4. When a developer is building a document archival tool that normalizes image orientation and changes the file type from TIFF to BMP for consistent storage.
 * 5. When an automated report generator has to rotate high‑resolution TIFF charts and output them as BMP files for fast rendering in third‑party reporting software.
 */
