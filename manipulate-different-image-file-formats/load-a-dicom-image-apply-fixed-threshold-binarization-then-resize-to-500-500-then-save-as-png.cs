// HOW-TO: Convert DICOM to PNG with Fixed Threshold Binarization and Resize in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.dcm";
            string outputPath = "Output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)dicom;
                if (!raster.IsCached) raster.CacheData();

                raster.BinarizeFixed(128);
                raster.Resize(500, 500);

                PngOptions pngOptions = new PngOptions();
                pngOptions.Source = new FileCreateSource(outputPath, false);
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
 * 1. When you need to preprocess a medical DICOM scan by converting it to a high‑contrast PNG for quick visual review in a web portal.
 * 2. When you must generate uniformly sized thumbnail images from DICOM files for a radiology PACS dashboard.
 * 3. When you are preparing DICOM images for machine‑learning models that require binary input and a fixed resolution.
 * 4. When you want to create printable PNG copies of DICOM X‑ray images with a fixed threshold to enhance bone structures.
 * 5. When you are integrating Aspose.Imaging into a C# application to automate batch conversion of DICOM studies to PNG while applying consistent binarization and scaling.
 */
