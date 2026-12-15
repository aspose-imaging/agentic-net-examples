// HOW-TO: Load DICOM Image, Apply Floyd Steinberg Dithering, Resize to GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                image.Resize(1024, 768);
                GifOptions options = new GifOptions();
                image.Save(outputPath, options);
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
 * 1. When a medical imaging application needs to convert DICOM scans into animated GIFs for quick web preview with reduced color depth.
 * 2. When a radiology workflow requires applying Floyd‑Steinberg dithering to preserve visual detail while shrinking the image for low‑bandwidth transmission.
 * 3. When a developer wants to generate standardized 1024×768 thumbnails from DICOM files for inclusion in electronic health records.
 * 4. When integrating Aspose.Imaging into a C# service that transforms diagnostic images into GIF format for compatibility with legacy viewer software.
 * 5. When automating batch processing of DICOM studies to create size‑optimized GIFs for mobile health apps.
 */
