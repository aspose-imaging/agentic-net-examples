// HOW-TO: Create PDF from EPS with Thumbnail Preview Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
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

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    var thumbOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = 200,
                        PageHeight = 200
                    };

                    var fullOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = epsImage.Width,
                        PageHeight = epsImage.Height
                    };

                    pdfOptions.MultiPageOptions = new MultiPageOptions
                    {
                        PageRasterizationOptions = new VectorRasterizationOptions[] { thumbOptions, fullOptions }
                    };

                    epsImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a PDF from an EPS logo and include a small thumbnail for quick preview in document browsers.
 * 2. When a web application must display a low‑resolution preview of a large vector illustration before downloading the full‑size PDF.
 * 3. When an automated reporting system converts EPS charts to multi‑page PDFs and wants the first page to act as a thumbnail index.
 * 4. When a digital asset management workflow requires embedding both a preview image and the original vector content in a single PDF file.
 * 5. When a desktop utility creates searchable PDFs from EPS files and needs a fast‑loading preview for users with limited bandwidth.
 */
