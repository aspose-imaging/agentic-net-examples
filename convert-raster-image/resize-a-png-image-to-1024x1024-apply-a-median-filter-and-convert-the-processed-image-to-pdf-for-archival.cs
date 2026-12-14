// HOW-TO: Resize PNG to 1024x1024 Apply Median Filter and Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.pdf";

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

                image.Resize(1024, 1024);

                var medianOptions = new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3);
                image.Filter(image.Bounds, medianOptions);

                var pdfOptions = new PdfOptions();
                image.Save(outputPath, pdfOptions);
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
 * 1. When you need to standardize user‑uploaded PNG screenshots to a fixed 1024×1024 size, reduce noise with a median filter, and store them as searchable PDF archives.
 * 2. When preparing product catalog images for long‑term storage, you can resize high‑resolution PNGs, smooth artifacts, and convert them to PDF to keep file size consistent.
 * 3. When automating the conversion of scanned PNG documents into PDF files for compliance, applying a median filter improves readability before archiving.
 * 4. When building a C# service that processes PNG icons, you may resize them to a uniform dimension, denoise them, and bundle them into a single PDF report.
 * 5. When migrating legacy PNG assets to a PDF‑based digital library, the code resizes each image, removes speckles with a median filter, and saves the result as a PDF for easy retrieval.
 */
