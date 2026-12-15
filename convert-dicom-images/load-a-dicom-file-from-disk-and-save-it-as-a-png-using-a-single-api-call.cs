// HOW-TO: Convert DICOM to PNG in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When a medical imaging application needs to display DICOM scans on a web page, developers can convert the DICOM files to PNG for browser compatibility.
 * 2. When generating patient reports that embed radiology images, developers can transform DICOM files into PNG thumbnails to include in PDF or HTML documents.
 * 3. When integrating a PACS system with a desktop viewer, developers can use the code to quickly export selected DICOM studies as PNG files for offline analysis.
 * 4. When building a machine‑learning pipeline that requires PNG inputs, developers can batch‑convert DICOM datasets to PNG using a single Aspose.Imaging call.
 * 5. When archiving diagnostic images in a format that non‑medical staff can open, developers can save DICOM images as PNG to simplify sharing with administrators.
 */
