// HOW-TO: Crop Top Right Quadrant of Image and Save as PDF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.png";
            string outputPath = "Output\\cropped.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int halfWidth = image.Width / 2;
                int halfHeight = image.Height / 2;
                int x = halfWidth;
                int y = 0;
                int width = image.Width - halfWidth;
                int height = halfHeight;

                Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(x, y, width, height);
                image.Crop(cropRect);

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    image.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract the upper‑right portion of a PNG screenshot and embed it in a PDF report.
 * 2. When generating printable PDFs that contain only a specific quadrant of a scanned document for archival purposes.
 * 3. When creating thumbnails of a selected area from a large raster image to include in a C# web application.
 * 4. When automating the conversion of a portion of a product photo into a PDF brochure page.
 * 5. When processing batch images to crop a defined region and output them as PDF files for compliance documentation.
 */
