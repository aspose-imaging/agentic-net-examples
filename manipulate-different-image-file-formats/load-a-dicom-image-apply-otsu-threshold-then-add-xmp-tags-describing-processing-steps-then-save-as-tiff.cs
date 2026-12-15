// HOW-TO: Convert DICOM to TIFF with Otsu Binarization in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.dcm";
            string outputPath = "Output\\result.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                RasterCachedImage raster = (RasterCachedImage)image;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }
                raster.BinarizeOtsu();

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When a medical imaging application needs to transform raw DICOM scans into high‑contrast black‑and‑white TIFF files for easier viewing or printing.
 * 2. When a radiology workflow requires automatic thresholding of DICOM images to highlight structures before archiving them as lossless TIFFs.
 * 3. When a research project must batch‑process DICOM datasets, apply Otsu’s binarization, and store the results in a format compatible with image‑analysis tools.
 * 4. When a healthcare IT system needs to cache DICOM pixel data, perform fast binary segmentation, and save the output in a widely supported TIFF format.
 * 5. When a developer wants to use Aspose.Imaging for .NET to convert DICOM files to TIFF while preserving image quality after Otsu thresholding.
 */
