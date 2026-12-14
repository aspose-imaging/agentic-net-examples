// HOW-TO: Convert BMP to PDF with Grayscale Filter in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-09
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.bmp");
            string outputPath = Path.Combine("Output", "filtered.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                var raster = image as Aspose.Imaging.RasterCachedImage;
                if (raster != null)
                {
                    if (!raster.IsCached)
                        raster.CacheData();

                    raster.Grayscale();
                }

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
 * 1. When you need to generate a printable PDF from legacy BMP scans while converting them to grayscale to reduce file size.
 * 2. When an application must batch‑process BMP assets and output them as PDF documents with a uniform grayscale appearance for archival purposes.
 * 3. When you want to embed a grayscale version of a BMP image into a PDF report generated from a C# backend.
 * 4. When a web service receives BMP uploads and must return a PDF with the image rendered in grayscale for compliance with monochrome printing standards.
 * 5. When you are creating a PDF catalog of product images stored as BMP files and require a simple grayscale conversion to maintain visual consistency.
 */
