// HOW-TO: Convert DICOM to PDF with Gaussian Blur and Brightness Adjustment in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.dcm");
            string outputPath = Path.Combine("Output", "result.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)dicom;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions());

                dicom.AdjustBrightness(15);

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    dicom.Save(outputPath, pdfOptions);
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
 * 1. When a healthcare application needs to anonymize and enhance a DICOM scan before embedding it in a patient PDF report.
 * 2. When a radiology workflow requires converting raw DICOM images to PDF while applying a Gaussian blur to reduce noise and increasing brightness for better visibility.
 * 3. When a medical imaging system must batch‑process DICOM files, smooth them, adjust contrast, and generate printable PDFs for archival.
 * 4. When a developer wants to create a PDF portfolio of diagnostic images with consistent brightness and a soft blur to protect patient privacy.
 * 5. When integrating Aspose.Imaging in a C# service that transforms DICOM scans into PDF documents with preprocessing filters for downstream analysis.
 */
