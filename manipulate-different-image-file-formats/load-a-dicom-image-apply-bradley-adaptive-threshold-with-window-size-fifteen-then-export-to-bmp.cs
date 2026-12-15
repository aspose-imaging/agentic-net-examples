// HOW-TO: Convert DICOM To BMP With Bradley Adaptive Threshold In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "image.dcm");
            string outputPath = Path.Combine("Output", "output.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                RasterCachedImage rci = (RasterCachedImage)image;
                if (!rci.IsCached) rci.CacheData();
                rci.BinarizeBradley(15);
                BmpOptions bmpOptions = new BmpOptions();
                image.Save(outputPath, bmpOptions);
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
 * 1. When a medical imaging application needs to display a DICOM scan as a high‑contrast black‑and‑white BMP for legacy Windows viewers.
 * 2. When a radiology workflow requires batch conversion of DICOM files to BMP after applying adaptive thresholding to highlight bone structures.
 * 3. When a developer wants to preprocess DICOM images for OCR by binarizing them with Bradley’s method before saving as BMP.
 * 4. When integrating Aspose.Imaging into a C# service that extracts diagnostic images from PACS and stores them as BMP thumbnails with a consistent 15‑pixel window threshold.
 * 5. When creating printable reports that embed DICOM scans as BMP images with uniform contrast using a 15‑pixel window adaptive threshold.
 */
