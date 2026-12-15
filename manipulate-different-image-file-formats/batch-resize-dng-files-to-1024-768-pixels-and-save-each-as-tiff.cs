// HOW-TO: Batch Resize DNG Images to 1024x768 and Convert to TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.dng");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".tiff");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var dngImage = (Aspose.Imaging.FileFormats.Dng.DngImage)Image.Load(inputPath))
                {
                    dngImage.Resize(1024, 768, ResizeType.NearestNeighbourResample);
                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    dngImage.Save(outputPath, tiffOptions);
                }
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
 * 1. When a photography studio needs to downscale raw DNG files to a standard 1024×768 size for quick preview generation and store them as TIFF for archival compatibility.
 * 2. When a scientific imaging pipeline must convert large batches of DNG microscope images to TIFF while preserving metadata and ensuring uniform dimensions for downstream analysis.
 * 3. When a web application requires automated processing of user‑uploaded DNG files, resizing them to 1024×768 and saving as TIFF to reduce bandwidth and support browsers that cannot display raw formats.
 * 4. When a print shop prepares client raw images by resizing DNG files to a fixed resolution and converting them to TIFF to meet print‑ready specifications.
 * 5. When a digital asset management system needs to batch process raw camera files, creating smaller TIFF copies with consistent dimensions for cataloging and fast searching.
 */
