// HOW-TO: Adjust Brightness Contrast and Gamma of DICOM and Save as PDF in C# (Aspose.Imaging for .NET)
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

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.AdjustBrightness(50);
                image.AdjustContrast(30f);
                image.AdjustGamma(1.2f);

                PdfOptions pdfOptions = new PdfOptions();
                image.Save(outputPath, pdfOptions);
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
 * 1. When a radiology application needs to enhance a DICOM X‑ray image’s visibility before archiving it as a searchable PDF report.
 * 2. When a healthcare integration service must batch‑process DICOM scans, apply uniform brightness, contrast, and gamma adjustments, and export them to PDF for electronic health records.
 * 3. When a medical imaging web portal wants to let users download adjusted DICOM images as PDF files that retain the visual improvements for easier viewing on any device.
 * 4. When a diagnostic software developer needs to convert DICOM images to PDF after applying specific image‑processing settings to meet regulatory presentation standards.
 * 5. When a hospital’s document management system requires automated conversion of DICOM files with calibrated brightness, contrast, and gamma into PDF format for printing and distribution.
 */
