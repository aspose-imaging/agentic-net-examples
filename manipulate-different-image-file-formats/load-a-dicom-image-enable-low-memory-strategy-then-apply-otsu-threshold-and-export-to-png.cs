// HOW-TO: Load DICOM Image, Apply Otsu Threshold, Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.dcm";
            string outputPath = "Output\\sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath, new LoadOptions { BufferSizeHint = 1024 * 1024 }))
            {
                if (image is RasterCachedImage rasterImage)
                {
                    if (!rasterImage.IsCached)
                        rasterImage.CacheData();

                    rasterImage.BinarizeOtsu();

                    PngOptions pngOptions = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };

                    image.Save(outputPath, pngOptions);
                }
                else
                {
                    Console.Error.WriteLine("Loaded image is not rasterizable.");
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
 * 1. When a medical imaging application must convert large DICOM scans to lightweight binary PNGs without exhausting RAM.
 * 2. When a radiology workflow needs to preprocess CT or MRI images using Otsu binarization before analysis in a .NET service.
 * 3. When a server‑side batch job processes thousands of DICOM files and must use Aspose.Imaging’s low‑memory loading to avoid out‑of‑memory errors.
 * 4. When a developer wants to generate high‑contrast PNG thumbnails from DICOM data for web viewers or reporting tools.
 * 5. When integrating Aspose.Imaging into a C# PACS system to automatically export thresholded DICOM images for machine‑learning pipelines.
 */
