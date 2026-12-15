// HOW-TO: Resize BMP Image With Nearest Neighbor And Convert To PDF In C# (Aspose.Imaging for .NET)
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

namespace ImageProcessingApp
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.bmp";
            string outputPdfPath = "output.pdf";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    int newWidth = Math.Max(1, image.Width / 2);
                    int newHeight = Math.Max(1, image.Height / 2);

                    image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath) ?? string.Empty);

                    var pdfOptions = new PdfOptions();
                    image.Save(outputPdfPath, pdfOptions);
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
 * 1. When you need to generate a smaller PDF preview of a large BMP diagram for faster web loading.
 * 2. When a legacy application stores scanned documents as BMP files and you must produce PDF reports without losing pixel accuracy.
 * 3. When creating thumbnails of BMP graphics for inclusion in PDF catalogs while preserving sharp edges using nearest‑neighbor scaling.
 * 4. When automating batch conversion of high‑resolution BMP assets to PDF format for archival storage with reduced file dimensions.
 * 5. When integrating image processing into a C# service that resizes BMP icons before embedding them into PDF invoices.
 */
