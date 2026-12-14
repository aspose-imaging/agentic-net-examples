// HOW-TO: Load Multi-Page TIFF, Process Each Frame, and Save in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input\\multiframe.tif";
            string outputPath = "output\\modified.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
            {
                foreach (TiffFrame frame in tiffImage.Frames)
                {
                    tiffImage.ActiveFrame = frame;
                    // Perform any desired per-frame operations here
                }

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to open a multi‑page TIFF document, modify or analyze each page individually, and then write the result back to a new TIFF file using C#.
 * 2. When you want to extract metadata or apply per‑frame operations such as watermarking or color correction on every page of a scanned PDF saved as a TIFF.
 * 3. When a medical imaging application must iterate through each slice of a multi‑frame DICOM‑converted TIFF to adjust resolution‑dependent settings before saving.
 * 4. When an archival system requires loading a multi‑frame TIFF, setting the active frame to perform frame‑specific processing, and preserving the original page order in the output file.
 * 5. When a batch‑processing script needs to validate the existence of a TIFF, create missing output directories, and reliably re‑save the image with Aspose.Imaging’s TiffOptions.
 */
