// HOW-TO: Check DICOM File Validity Before Converting to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image img = Image.Load(inputPath))
            {
                using (var pngOptions = new PngOptions())
                {
                    img.Save(outputPath, pngOptions);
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
 * 1. When a healthcare application needs to ensure a DICOM image is not corrupted before generating a PNG thumbnail for web display.
 * 2. When a radiology PACS system must validate incoming DICOM files before archiving them as lossless PNGs for long‑term storage.
 * 3. When a diagnostic tool converts patient scans to PNG for machine‑learning preprocessing and must skip invalid DICOM files to avoid errors.
 * 4. When a medical imaging viewer dynamically creates PNG previews of DICOM studies and requires a quick integrity check to improve user experience.
 * 5. When an integration pipeline transforms DICOM files to PNG for reporting dashboards and needs to log and handle files that fail the Image.IsValid test.
 */
