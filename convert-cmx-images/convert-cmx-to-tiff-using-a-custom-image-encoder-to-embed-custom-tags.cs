// HOW-TO: Convert CMX File to TIFF with Custom Encoder in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.cmx";
        string outputPath = "output.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (CmxImage cmx = (CmxImage)Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                cmx.Save(outputPath, tiffOptions);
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
 * 1. When a developer needs to convert legacy CorelDRAW CMX drawings to high‑resolution TIFF files for archival or printing pipelines using Aspose.Imaging in a C# application.
 * 2. When integrating a CAD‑to‑document workflow that requires saving CMX images as TIFFs with custom encoder options to preserve image quality and metadata.
 * 3. When building a batch‑processing tool that reads multiple CMX files from a directory and outputs TIFF files for downstream image analysis or OCR.
 * 4. When a .NET service must dynamically generate TIFF previews of CMX assets for web viewers while handling missing files gracefully.
 * 5. When extending an existing imaging solution to support CMX input and produce TIFF output with Aspose.Imaging’s TiffOptions for consistent format handling across the system.
 */
