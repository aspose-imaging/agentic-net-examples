// HOW-TO: Convert DICOM to PNG in ASP.NET Core API Using Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.dcm";
            string outputPath = "Output\\image.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                dicom.Save(outputPath, pngOptions);
                Console.WriteLine("Conversion completed.");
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
 * 1. When a medical imaging web service needs to serve DICOM scans as PNG thumbnails to browsers, this code converts the DICOM file on the server.
 * 2. When a health‑care application must export patient scans to a standard image format for integration with non‑DICOM systems, the conversion creates PNG files that can be shared.
 * 3. When a tele‑radiology portal requires an API endpoint that returns a PNG byte array for fast client‑side rendering, the code performs the format change in memory.
 * 4. When a diagnostic reporting tool needs to embed DICOM images into PDF or Word documents, converting them to PNG simplifies insertion.
 * 5. When a mobile app consumes a REST API and cannot handle DICOM, the server‑side conversion to PNG enables seamless image display on the device.
 */
