// HOW-TO: Resize PNG, Apply Gaussian Blur, and Save as PDF in C# (Aspose.Imaging for .NET)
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

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\input.png";
            string outputPath = "Output\\blurred.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Resize(1024, 768);

                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.5f);
                image.Filter(image.Bounds, blurOptions);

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
 * 1. When you need to generate a low‑resolution PDF preview of a high‑resolution PNG with a softened appearance for client review.
 * 2. When creating thumbnails for a web gallery that require a specific 1024×768 size and a subtle blur to hide sensitive details before publishing.
 * 3. When preparing print‑ready PDFs from PNG assets while applying a Gaussian blur to simulate depth‑of‑field effects in marketing materials.
 * 4. When automating a workflow that converts uploaded PNG images into blurred PDF samples for QA testing of image processing pipelines.
 * 5. When building a C# application that resizes user‑provided PNGs, adds a blur filter, and outputs a PDF for easy sharing across platforms.
 */
