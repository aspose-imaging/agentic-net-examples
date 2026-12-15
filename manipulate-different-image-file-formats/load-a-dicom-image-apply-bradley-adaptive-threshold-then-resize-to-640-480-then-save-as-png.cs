// HOW-TO: Convert DICOM to PNG with Bradley Threshold and Resize in C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        string inputPath = "Input\\input.dcm";
        string outputPath = "Output\\output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)dicom;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                double threshold = 0.15;
                raster.BinarizeBradley(threshold);
                raster.Resize(640, 480);

                PngOptions pngOptions = new PngOptions();
                raster.Save(outputPath, pngOptions);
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
 * 1. When a medical imaging application needs to display DICOM scans as lightweight PNG thumbnails with enhanced contrast.
 * 2. When a radiology web portal must preprocess DICOM files by binarizing and scaling them for fast browser rendering.
 * 3. When a research project requires converting DICOM images to PNG for integration with machine‑learning pipelines that accept raster formats.
 * 4. When a hospital’s PACS system needs to generate printable PNG copies of DICOM studies after applying adaptive thresholding.
 * 5. When a developer wants to automate batch processing of DICOM files to create uniformly sized PNG assets for a mobile health app.
 */
