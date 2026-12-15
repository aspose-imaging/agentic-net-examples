// HOW-TO: Batch Convert DICOM to PNG with Gamma Adjustment in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "InputDicom";
            string outputDirectory = "OutputPng";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.dcm");

            foreach (var inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (DicomImage image = (DicomImage)Aspose.Imaging.Image.Load(inputPath, new Aspose.Imaging.LoadOptions { BufferSizeHint = 1048576 }))
                {
                    image.AdjustGamma(1.2f);

                    PngOptions options = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };

                    image.Save(outputPath, options);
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
 * 1. When a medical imaging application must quickly transform a folder of DICOM scans into PNG files for web viewing while applying gamma correction to improve brightness.
 * 2. When a radiology workflow needs to process large DICOM datasets on limited memory by using a buffer size hint for high‑performance loading before exporting to PNG.
 * 3. When a research tool requires automated batch conversion of DICOM images to PNG format with consistent gamma settings for downstream analysis in C#.
 * 4. When a hospital's PACS integration script must generate thumbnail PNGs from DICOM files on the fly, adjusting gamma to enhance visual contrast.
 * 5. When a developer builds a command‑line utility that reads multiple DICOM files, applies a gamma boost, and saves them as PNGs using Aspose.Imaging’s efficient memory strategy.
 */
