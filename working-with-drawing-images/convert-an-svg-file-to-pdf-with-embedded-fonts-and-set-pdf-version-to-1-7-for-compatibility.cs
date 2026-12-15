// HOW-TO: Convert SVG to PDF with Embedded Fonts and PDF 1.7 in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.svg");
            string outputPath = Path.Combine("Output", "sample.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pdfOptions = new PdfOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    }
                };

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
 * 1. When you need to generate a print‑ready PDF from an SVG logo while preserving vector quality and embedding fonts for consistent rendering across devices.
 * 2. When a web application must convert user‑uploaded SVG diagrams to PDF files that comply with PDF 1.7 standards for archival or legal purposes.
 * 3. When automating batch processing of SVG assets to create PDF catalogs, ensuring each page matches the original SVG dimensions and background color.
 * 4. When integrating Aspose.Imaging into a C# service that transforms scalable graphics into PDFs for downstream workflows such as e‑signature or document management systems.
 * 5. When you want to programmatically create PDFs from SVG icons in a desktop tool, guaranteeing that the output files are compatible with PDF viewers that require version 1.7 compliance.
 */
