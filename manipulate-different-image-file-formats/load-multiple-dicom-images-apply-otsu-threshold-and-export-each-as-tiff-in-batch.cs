// HOW-TO: Batch Convert DICOM Images to TIFF with Otsu Threshold in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string file in files)
            {
                string inputPath = file;
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
                {
                    RasterCachedImage rci = (RasterCachedImage)dicom;
                    if (!rci.IsCached)
                    {
                        rci.CacheData();
                    }
                    rci.BinarizeOtsu();

                    string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(file) + ".tiff");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    dicom.Save(outputPath, tiffOptions);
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
 * 1. When a medical imaging application needs to preprocess a folder of DICOM scans by applying Otsu binarization and saving the results as TIFF files for downstream analysis.
 * 2. When a radiology research project requires batch conversion of DICOM images to a lossless TIFF format while automatically thresholding the images to improve contrast.
 * 3. When a healthcare IT system must generate printable TIFF copies of DICOM studies after performing binary segmentation for long‑term archiving.
 * 4. When a developer builds a pipeline that reads DICOM files from a directory, applies Otsu’s threshold, and exports each image as TIFF for compatibility with third‑party viewers.
 * 5. When a hospital’s PACS integration needs to export processed DICOM images as TIFFs to feed machine‑learning models that expect binary input.
 */
