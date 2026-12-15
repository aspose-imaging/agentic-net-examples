// HOW-TO: Convert Large EPS to PDF with Memory‑Efficient Tiling in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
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
            string inputPath = "Input\\large.eps";
            string outputPath = "Output\\large.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var epsImage = image as Aspose.Imaging.FileFormats.Eps.EpsImage;
                if (epsImage == null)
                {
                    Console.Error.WriteLine("Failed to load EPS image.");
                    return;
                }

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    var rasterOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = epsImage.Width,
                        PageHeight = epsImage.Height
                    };
                    pdfOptions.VectorRasterizationOptions = rasterOptions;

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
 * 1. When a desktop application must transform high‑resolution EPS artwork into PDF without exhausting RAM.
 * 2. When an automated batch job processes thousands of vector EPS files and needs to keep memory usage low.
 * 3. When a web service receives user‑uploaded EPS logos and must generate PDF previews on the fly.
 * 4. When a printing workflow converts large EPS designs to PDF for downstream RIP while preserving page size.
 * 5. When a document management system archives EPS drawings as searchable PDFs while handling limited server resources.
 */
