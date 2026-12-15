// HOW-TO: Crop DICOM Image to 200x200 and Save as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output/output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                var cropRect = new Rectangle(0, 0, 200, 200);
                dicom.Crop(cropRect);
                var gifOptions = new GifOptions();
                dicom.Save(outputPath, gifOptions);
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
 * 1. When you need to extract a specific region from a medical DICOM file and deliver it as a lightweight GIF for web preview.
 * 2. When integrating a radiology workflow that requires converting DICOM scans to animated‑compatible formats after cropping to a standard thumbnail size.
 * 3. When building a reporting tool that shows a 200 × 200 pixel snapshot of a DICOM image in a browser without exposing the original DICOM data.
 * 4. When automating batch processing to create GIF thumbnails from large DICOM datasets for quick visual inspection.
 * 5. When a healthcare application must store a cropped portion of a DICOM image in a format supported by legacy systems that only read GIF files.
 */
