// HOW-TO: Adjust Gamma of DICOM Image and Save as BMP in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.dcm";
            string outputPath = "output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.AdjustGamma(1.2f);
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
 * 1. When a medical imaging application needs to convert DICOM scans to BMP for display on Windows devices while applying a gamma correction to improve brightness.
 * 2. When developers are building a radiology workflow that requires exporting DICOM files to a standard bitmap format for integration with legacy software that only supports BMP.
 * 3. When a research tool must preprocess DICOM images by adjusting gamma to a specific value before performing image analysis that expects BMP input.
 * 4. When an automated batch process has to read DICOM files, enhance their contrast via gamma adjustment, and store the results as BMP files for archival or reporting purposes.
 * 5. When a C# program needs to load a DICOM image, apply a 1.2 gamma correction to match monitor calibration, and save the result as a BMP to be used in documentation or presentations.
 */
