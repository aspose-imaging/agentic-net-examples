// HOW-TO: Batch Convert DICOM Images to GIF with Contrast Adjustment in C# (Aspose.Imaging for .NET)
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

namespace DicomBatchProcessor
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "input";
                string outputDirectory = "output";

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                string[] dicomFiles = Directory.GetFiles(inputDirectory, "*.dcm");

                foreach (string dicomPath in dicomFiles)
                {
                    if (!File.Exists(dicomPath))
                    {
                        Console.Error.WriteLine($"File not found: {dicomPath}");
                        continue;
                    }

                    using (DicomImage image = (DicomImage)Image.Load(dicomPath))
                    {
                        image.AdjustContrast(1.3f);

                        string outputPath = Path.Combine(
                            outputDirectory,
                            Path.GetFileNameWithoutExtension(dicomPath) + ".gif");

                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        image.Save(outputPath, new GifOptions());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a medical imaging application must quickly generate animated previews of a series of DICOM scans with enhanced contrast for web display.
 * 2. When a radiology workflow needs to export multiple patient DICOM files as lightweight GIFs after applying a uniform contrast boost for easier viewing on mobile devices.
 * 3. When a research project requires batch processing of DICOM images to improve visibility and then store them in a format compatible with legacy reporting tools.
 * 4. When an automated server script has to read a folder of DICOM files, adjust their contrast by a factor of 1.3, and save the results as GIFs for integration into a PACS archive.
 * 5. When a developer wants to use Aspose.Imaging in C# to streamline the conversion of DICOM datasets into GIFs while applying consistent image enhancement across all files.
 */
