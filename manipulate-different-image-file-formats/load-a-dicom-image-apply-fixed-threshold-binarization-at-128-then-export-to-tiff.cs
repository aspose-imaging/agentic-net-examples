// HOW-TO: Convert DICOM Image to Binarized TIFF with Fixed Threshold in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\image.dcm";
        string outputPath = "Output\\result.tiff";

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
                RasterCachedImage rci = (RasterCachedImage)dicom;
                if (!rci.IsCached)
                {
                    rci.CacheData();
                }

                rci.BinarizeFixed(128);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                rci.Save(outputPath, tiffOptions);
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
 * 1. When you need to prepare a medical DICOM scan for archival by converting it to a high‑contrast black‑and‑white TIFF file.
 * 2. When a radiology application requires a fixed‑threshold binary version of a DICOM image for faster pattern‑recognition algorithms.
 * 3. When you must generate printable, lossless TIFF copies of DICOM images for inclusion in patient reports.
 * 4. When integrating a C# workflow that extracts DICOM data, applies a 128‑level threshold, and saves the result for downstream image‑processing pipelines.
 * 5. When creating a batch process that transforms DICOM files into binarized TIFFs to reduce file size for storage on a PACS server.
 */
