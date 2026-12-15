// HOW-TO: Apply Gaussian Blur to PNG and Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.png";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var blurOptions = new GaussianBlurFilterOptions()
                {
                    Radius = 5,
                    Sigma = 1.0f
                };
                raster.Filter(raster.Bounds, blurOptions);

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
 * 1. When you need to generate a PDF report that includes a softened version of a PNG logo for a marketing brochure.
 * 2. When you want to preprocess scanned PNG images by blurring them before embedding them into a PDF invoice to protect sensitive details.
 * 3. When creating printable PDFs from PNG screenshots where a subtle blur improves visual consistency across different devices.
 * 4. When automating the conversion of PNG product photos with a Gaussian blur effect into PDF catalogs for online publishing.
 * 5. When developing a C# application that must apply a blur filter to PNG assets and output them as PDF files for archival or compliance purposes.
 */
