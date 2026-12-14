// HOW-TO: Verify Pixel Data Unchanged When Converting DICOM to PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.dcm";
            string outputPath = "Output/sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image dicomImage = Image.Load(inputPath))
            {
                using (PngOptions pngOptions = new PngOptions())
                {
                    dicomImage.Save(outputPath, pngOptions);
                }

                RasterCachedImage dicomRaster = dicomImage as RasterCachedImage;
                if (dicomRaster != null)
                {
                    if (!dicomRaster.IsCached) dicomRaster.CacheData();
                    int[] dicomPixels = dicomRaster.LoadArgb32Pixels(dicomRaster.Bounds);

                    using (Image pngImage = Image.Load(outputPath))
                    {
                        RasterCachedImage pngRaster = pngImage as RasterCachedImage;
                        if (pngRaster != null)
                        {
                            if (!pngRaster.IsCached) pngRaster.CacheData();
                            int[] pngPixels = pngRaster.LoadArgb32Pixels(pngRaster.Bounds);

                            bool unchanged = dicomPixels.Length == pngPixels.Length && dicomPixels.SequenceEqual(pngPixels);
                            Console.WriteLine(unchanged ? "Pixel data unchanged." : "Pixel data differs.");
                        }
                    }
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
 * 1. When you need to ensure diagnostic image integrity after exporting DICOM scans to PNG for web display.
 * 2. When validating that a medical imaging pipeline preserves exact pixel values during format conversion in a C# application.
 * 3. When comparing original DICOM pixel arrays with PNG pixel arrays to detect any loss before archiving images.
 * 4. When automating quality‑control checks that confirm no alteration of grayscale or color data after saving DICOM as PNG.
 * 5. When building a compliance test to guarantee that pixel‑by‑pixel data remains identical across different image formats in .NET.
 */
