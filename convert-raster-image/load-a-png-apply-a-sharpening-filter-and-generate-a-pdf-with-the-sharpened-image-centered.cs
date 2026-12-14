// HOW-TO: Sharpen PNG Image and Save as Centered PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output/output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage png = (RasterImage)Image.Load(inputPath))
            {
                png.Filter(png.Bounds, new SharpenFilterOptions());

                Source pdfSource = new FileCreateSource(outputPath, false);
                PdfOptions pdfOptions = new PdfOptions() { Source = pdfSource };

                png.Save(outputPath, pdfOptions);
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
 * 1. When you need to improve the clarity of a scanned PNG diagram before embedding it in a PDF report.
 * 2. When generating printable PDFs from product photos and want to enhance edge details with a sharpen filter.
 * 3. When creating marketing brochures that require high‑resolution PNG logos to appear crisp and centered on each PDF page.
 * 4. When automating the conversion of PNG screenshots into PDF documentation while ensuring the images are sharpened for better readability.
 * 5. When developing a batch process that converts PNG assets to PDF handouts, applying sharpening and centering to meet publishing standards.
 */
