// HOW-TO: Convert JPEG to Grayscale Image in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output\\grayscale.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster && !raster.IsCached)
                {
                    raster.CacheData();
                }

                JpegOptions options = new JpegOptions
                {
                    ColorType = JpegCompressionColorMode.Grayscale
                };

                image.Save(outputPath, options);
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
 * 1. When a web application needs to reduce file size by converting color JPEG photos to grayscale before uploading them to a server.
 * 2. When a desktop tool processes scanned documents and must save them as grayscale JPEGs for better OCR accuracy.
 * 3. When an e‑commerce platform wants to generate grayscale product thumbnails to create a uniform catalog appearance.
 * 4. When a reporting system automatically converts user‑uploaded color images to grayscale for printing in black‑and‑white reports.
 * 5. When a batch‑processing script needs to cache raster data and save images as grayscale JPEGs to meet a legacy system’s format requirements.
 */
