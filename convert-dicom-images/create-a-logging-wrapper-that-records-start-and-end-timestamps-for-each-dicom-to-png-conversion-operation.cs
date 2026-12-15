// HOW-TO: Log Start and End Times for DICOM to PNG Conversion in C# (Aspose.Imaging for .NET)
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

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                ConversionLogger logger = new ConversionLogger();
                logger.Convert(inputPath, outputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    class ConversionLogger
    {
        public void Convert(string inputPath, string outputPath)
        {
            DateTime start = DateTime.Now;
            Console.WriteLine($"Conversion started at {start:O} for {inputPath}");

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
            }

            DateTime end = DateTime.Now;
            Console.WriteLine($"Conversion ended at {end:O} for {outputPath}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to audit how long each DICOM to PNG conversion takes in a medical imaging pipeline.
 * 2. When you want to generate a simple console log of conversion timestamps for troubleshooting batch processing of radiology files.
 * 3. When you must record conversion start and finish times to comply with regulatory reporting for image handling in healthcare applications.
 * 4. When you are building a performance monitoring tool that tracks the duration of image format conversions in a C# service.
 * 5. When you need to verify that a DICOM file was successfully transformed to PNG and capture the exact timestamps for logging or debugging purposes.
 */
