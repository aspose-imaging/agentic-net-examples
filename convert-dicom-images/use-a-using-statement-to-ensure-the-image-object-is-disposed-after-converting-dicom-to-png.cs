// HOW-TO: Convert DICOM to PNG in C# with Using Statement (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;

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

                using (DicomImage image = (DicomImage)Image.Load(inputPath))
                {
                    PngOptions options = new PngOptions();
                    image.Save(outputPath, options);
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
 * 1. When a medical imaging application needs to display DICOM scans in a web browser, developers can convert the DICOM files to PNG using Aspose.Imaging in C# and ensure the image object is properly disposed.
 * 2. When processing large batches of radiology images on a server, using a using statement prevents memory leaks while converting each DICOM file to a lightweight PNG for archival or analysis.
 * 3. When integrating DICOM data into a Windows desktop reporting tool, developers can transform the DICOM image to PNG on‑the‑fly and rely on automatic disposal to keep the application responsive.
 * 4. When building a cloud‑based service that accepts DICOM uploads and returns PNG thumbnails, the code safely loads and saves the image while guaranteeing resource cleanup.
 * 5. When creating a diagnostic mobile app that needs to preview DICOM studies as PNGs, the using block ensures the image is released after conversion, reducing the app’s memory footprint.
 */
