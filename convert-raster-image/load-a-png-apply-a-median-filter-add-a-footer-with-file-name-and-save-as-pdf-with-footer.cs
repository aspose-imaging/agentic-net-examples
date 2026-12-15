// HOW-TO: Add Filename Footer to PNG, Apply Median Filter, Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.png";
            string outputPath = "Output/result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                // Apply median filter with size 3
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                // Add footer with file name
                Font font = new Font("Arial", 12);
                using (SolidBrush brush = new SolidBrush(Color.Black))
                {
                    Graphics graphics = new Graphics(raster);
                    string fileName = Path.GetFileName(inputPath);
                    PointF location = new PointF(10, raster.Height - 20);
                    graphics.DrawString(fileName, font, brush, location);
                }

                // Save as PDF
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

/*
 * Real-World Use Cases:
 * 1. When you need to clean up a scanned PNG image with a median filter before embedding it in a PDF report.
 * 2. When you want to automatically annotate each exported PDF with the original PNG file name as a footer for traceability.
 * 3. When you are generating PDF documents from a batch of PNG assets and require consistent image preprocessing and branding.
 * 4. When you must convert PNG graphics to PDF while preserving image quality and adding metadata without using external tools.
 * 5. When you are building a C# application that creates printable PDFs from PNGs and needs to include a file name label at the bottom of each page.
 */
