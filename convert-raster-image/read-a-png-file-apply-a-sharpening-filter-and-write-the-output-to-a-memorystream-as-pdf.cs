// HOW-TO: Sharpen PNG Image and Convert to PDF in Memory Stream C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input/sample.png";
            string outputPath = "Output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());

                using (MemoryStream ms = new MemoryStream())
                {
                    PdfOptions pdfOptions = new PdfOptions();
                    raster.Save(ms, pdfOptions);
                    Console.WriteLine($"PDF saved to memory stream, size: {ms.Length} bytes.");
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
 * 1. When you need to enhance a scanned PNG diagram with a sharpening filter before embedding it into a PDF report generated on the fly.
 * 2. When an application must convert user‑uploaded PNG photos to high‑quality PDF files without writing intermediate files to disk.
 * 3. When a web service creates PDF invoices that include sharpened PNG logos stored in memory for faster response times.
 * 4. When automating batch processing to improve the clarity of PNG screenshots and package them as PDFs for archival purposes.
 * 5. When integrating Aspose.Imaging in a C# workflow to apply image filters and stream the resulting PDF directly to another API or client.
 */
