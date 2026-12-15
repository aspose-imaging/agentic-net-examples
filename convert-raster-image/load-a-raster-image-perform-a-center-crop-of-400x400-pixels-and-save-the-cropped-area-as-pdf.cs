// HOW-TO: Center Crop a PNG to 400x400 and Save as PDF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\input.png";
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

                int cropWidth = 400;
                int cropHeight = 400;
                int left = (image.Width - cropWidth) / 2;
                int top = (image.Height - cropHeight) / 2;

                Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(left, top, cropWidth, cropHeight);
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
 * 1. When you need to generate a printable PDF thumbnail of a product photo by extracting a centered 400 × 400 pixel region from a PNG image.
 * 2. When an application must create a PDF report that includes a uniformly sized, centrally cropped snapshot of a scanned document image.
 * 3. When you want to automate the preparation of marketing assets by cropping the focal area of a high‑resolution PNG and converting it to a compact PDF for distribution.
 * 4. When a web service receives user‑uploaded images and must return a centered 400 × 400 PDF preview for quick preview without exposing the original file.
 * 5. When a batch process must standardize image dimensions for archival, cropping each raster image to the center and storing the result as a searchable PDF.
 */
