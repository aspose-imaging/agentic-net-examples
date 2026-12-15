// HOW-TO: Batch Increase Brightness of DICOM Images and Save as PNG in C# (Aspose.Imaging for .NET)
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
            string inputDirectory = "input";
            string outputDirectory = "output";

            string[] dicomFiles = Directory.GetFiles(inputDirectory, "*.dcm");

            foreach (string inputPath in dicomFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (DicomImage image = (DicomImage)Image.Load(inputPath))
                {
                    image.AdjustBrightness(10);

                    string fileName = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileName + ".png");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    PngOptions pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When a medical imaging application needs to enhance a series of DICOM scans before converting them to PNG for web display.
 * 2. When a radiology workflow requires bulk brightening of DICOM files to improve visual inspection and then archive them as lossless PNGs.
 * 3. When a research project must preprocess multiple DICOM images by adjusting brightness and store them in a format compatible with standard image viewers.
 * 4. When a hospital IT system automates the conversion of DICOM studies to PNG thumbnails with consistent brightness for integration into patient portals.
 * 5. When a developer builds a batch processing tool that reads DICOM files, applies a brightness offset, and outputs PNGs for downstream machine‑learning pipelines.
 */
