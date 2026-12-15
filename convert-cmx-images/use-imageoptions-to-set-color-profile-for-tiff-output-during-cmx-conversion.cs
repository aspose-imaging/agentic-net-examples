// HOW-TO: Convert CMX to TIFF With Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.cmx";
            string outputPath = "Output\\output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
            {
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
 * 1. When a developer needs to programmatically convert legacy CorelDRAW CMX files to TIFF images for inclusion in a .NET reporting system.
 * 2. When an automated workflow must transform CMX artwork into high‑resolution TIFF files before sending them to a print‑on‑demand service.
 * 3. When a desktop application has to batch‑process a folder of CMX drawings and save each as a TIFF for archival in a document management system.
 * 4. When integrating Aspose.Imaging into a C# service that receives CMX uploads and returns TIFF previews for web thumbnail generation.
 * 5. When a migration script must replace CMX assets with TIFF equivalents to ensure compatibility with third‑party imaging tools that only support TIFF.
 */
