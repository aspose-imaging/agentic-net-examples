// HOW-TO: Convert PSD File to TIFF Image Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.psd";
        string outputPath = "output.tiff";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
                outputDir = ".";
            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                var tiffOptions = new TiffOptions(Aspose.Imaging.FileFormats.Tiff.Enums.TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When a web application needs to display Photoshop documents in a format supported by all browsers, developers can convert PSD files to TIFF using Aspose.Imaging in C#.
 * 2. When an automated workflow must archive design assets in a lossless, print‑ready format, the code can transform PSD files into TIFF for long‑term storage.
 * 3. When a batch‑processing script has to prepare Photoshop files for a high‑resolution printing pipeline, converting each PSD to TIFF ensures compatibility with RIP software.
 * 4. When a legacy system only accepts TIFF images, developers can use this code to import user‑provided PSD files without manual conversion.
 * 5. When generating preview images for a digital asset management system, converting PSDs to TIFF provides a high‑quality, multi‑page representation that can be further processed.
 */
