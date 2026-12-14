// HOW-TO: Convert DICOM to PNG and Compare File Sizes in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.dcm";
            string outputPath = "Output/sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                dicom.Save(outputPath, pngOptions);
            }

            long inputSize = new FileInfo(inputPath).Length;
            long outputSize = new FileInfo(outputPath).Length;

            Console.WriteLine($"Input DICOM size: {inputSize} bytes");
            Console.WriteLine($"Output PNG size: {outputSize} bytes");
            Console.WriteLine($"Size difference: {outputSize - inputSize} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to verify that converting a DICOM medical image to PNG reduces storage size for archival purposes.
 * 2. When building an automated pipeline that extracts diagnostic images from DICOM files and saves them as PNG for web display, you can use this code to confirm the output file size.
 * 3. When writing unit tests to ensure that Aspose.Imaging correctly preserves image data while changing format from DICOM to PNG in a C# application.
 * 4. When comparing the bandwidth impact of transmitting PNG images versus original DICOM files in a telemedicine solution.
 * 5. When validating that a newly added DICOM file can be successfully loaded, converted, and saved without errors in a hospital’s imaging software.
 */
