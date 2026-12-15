// HOW-TO: Convert EPS with Embedded Images to High Resolution PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Eps;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.eps";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image loadedImage = Aspose.Imaging.Image.Load(inputPath))
            {
                var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)loadedImage;

                var rasterOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Aspose.Imaging.Color.White,
                    PageWidth = epsImage.Width * 2,
                    PageHeight = epsImage.Height * 2
                };

                var pdfOptions = new PdfOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };

                epsImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate print‑ready PDFs from EPS artwork that contains raster graphics, preserving detail at double the original size.
 * 2. When a publishing workflow requires converting vector EPS files to PDFs while ensuring a white background for consistent appearance.
 * 3. When an e‑commerce platform must create high‑resolution PDF catalogs from designer EPS files that include embedded images.
 * 4. When a document automation system needs to batch‑process EPS files into PDFs with increased pixel density for archival quality.
 * 5. When a graphic‑design application wants to export EPS drawings to PDF for detailed proofs without losing embedded bitmap quality.
 */
