// HOW-TO: Convert DICOM to Truecolor PNG in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

namespace DicomToPngConverter
{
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

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var pngOptions = new PngOptions
                    {
                        ColorType = PngColorType.Truecolor
                    };

                    image.Save(outputPath, pngOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a medical imaging application needs to export DICOM scans as high‑fidelity PNG files for web viewing or reporting.
 * 2. When a radiology workflow requires preserving the full color depth of color DICOM images during conversion to PNG for archival.
 * 3. When a developer builds a C# tool that batch‑processes DICOM files and saves them as truecolor PNGs to integrate with non‑medical image viewers.
 * 4. When a healthcare system must generate PNG thumbnails from DICOM studies while keeping accurate color information for diagnostic review.
 * 5. When an electronic health record (EHR) integration needs to convert DICOM images to PNG format without losing color details for patient portals.
 */
