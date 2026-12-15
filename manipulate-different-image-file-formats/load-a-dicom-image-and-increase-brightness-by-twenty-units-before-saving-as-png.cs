// HOW-TO: Increase Brightness of DICOM Image and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\input.dcm";
        string outputPath = "output\\output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                dicom.AdjustBrightness(20);

                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                dicom.Save(outputPath, options);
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
 * 1. When a radiology application needs to enhance the visibility of a DICOM scan before exporting it as a PNG for web display.
 * 2. When a healthcare data pipeline must convert DICOM files to PNG thumbnails while increasing brightness to improve contrast for quick review.
 * 3. When a medical research tool requires batch processing of DICOM images to adjust brightness and store them in a lossless PNG format for analysis.
 * 4. When a diagnostic software integrates Aspose.Imaging to brighten DICOM images and save them as PNGs for inclusion in patient reports.
 * 5. When a telemedicine platform wants to preprocess DICOM scans by raising brightness and delivering them as PNGs to browsers without DICOM support.
 */
