// HOW-TO: Resize PNG to Max Width 1200 and Convert to PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.png";
                string outputPath = "output/output.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached) image.CacheData();

                    if (image.Width > 1200)
                    {
                        int newWidth = 1200;
                        int newHeight = (int)((double)image.Height * newWidth / image.Width);
                        image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);
                    }

                    PdfOptions pdfOptions = new PdfOptions();
                    image.Save(outputPath, pdfOptions);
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
 * 1. When a web application needs to generate printable PDF reports from user‑uploaded PNG screenshots while ensuring the images do not exceed 1200 px in width.
 * 2. When an e‑commerce platform must shrink large product PNG images to a web‑friendly size before embedding them in PDF catalogs.
 * 3. When a document‑automation script has to batch‑process PNG assets, resize them to a consistent width, and bundle them into PDF invoices.
 * 4. When a mobile backend service receives high‑resolution PNG photos and must reduce their dimensions for PDF email attachments without distorting the aspect ratio.
 * 5. When a desktop utility converts PNG graphics to PDF for archival purposes, automatically scaling down any image wider than 1200 pixels.
 */
