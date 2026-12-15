// HOW-TO: Resize Image to 150x150 Thumbnail and Save as PDF in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\source.jpg";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage source = (RasterImage)Image.Load(inputPath))
            {
                int thumbWidth = 150;
                int thumbHeight = 150;

                source.Resize(thumbWidth, thumbHeight, ResizeType.NearestNeighbourResample);

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    source.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a 150 × 150 pixel preview of a JPEG and deliver it as a PDF using Aspose.Imaging for .NET.
 * 2. When building a photo catalog where each page shows a thumbnail image embedded in a PDF document.
 * 3. When converting high‑resolution raster images into small PDF files to reduce email attachment size.
 * 4. When automating printable handouts that require only a resized image placed on a PDF page.
 * 5. When creating a web API that accepts an uploaded image, creates a thumbnail, and returns the result as a PDF.
 */
