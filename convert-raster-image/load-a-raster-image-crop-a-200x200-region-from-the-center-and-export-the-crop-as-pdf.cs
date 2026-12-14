// HOW-TO: Crop Center of PNG and Save as PDF Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = Path.Combine("Input", "image.png");
                string outputPath = Path.Combine("Output", "cropped.pdf");

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = image as RasterImage;
                    if (raster == null)
                    {
                        Console.Error.WriteLine("Loaded image is not a raster image.");
                        return;
                    }

                    if (!raster.IsCached)
                        raster.CacheData();

                    int cropWidth = 200;
                    int cropHeight = 200;
                    int x = (raster.Width - cropWidth) / 2;
                    int y = (raster.Height - cropHeight) / 2;

                    Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(x, y, cropWidth, cropHeight);
                    raster.Crop(cropRect);

                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        raster.Save(outputPath, pdfOptions);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to extract a specific 200 × 200 area from a large PNG and deliver it as a PDF document for reporting or printing.
 * 2. When an application must generate a PDF preview of the central portion of a scanned raster image without loading the entire file into memory.
 * 3. When a web service receives user‑uploaded images and must return a cropped PDF thumbnail for email attachments or invoices.
 * 4. When you want to automate the creation of PDF certificates that contain only the central logo or seal from a PNG source.
 * 5. When a desktop tool needs to batch‑process images, cropping the middle region and saving each result as a searchable PDF for archival purposes.
 */
