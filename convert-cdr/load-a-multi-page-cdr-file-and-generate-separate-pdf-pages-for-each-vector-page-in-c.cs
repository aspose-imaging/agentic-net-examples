// HOW-TO: Convert Multi‑Page CDR to Individual PDF Pages in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.cdr";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    int pageCount = multipage.PageCount;
                    for (int i = 0; i < pageCount; i++)
                    {
                        string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.pdf");
                        string outDir = Path.GetDirectoryName(outputPath);
                        if (!string.IsNullOrWhiteSpace(outDir))
                        {
                            Directory.CreateDirectory(outDir);
                        }

                        using (PdfOptions pdfOptions = new PdfOptions())
                        {
                            pdfOptions.MultiPageOptions = new MultiPageOptions(new IntRange(i, 1));
                            pdfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                            {
                                BackgroundColor = Color.White,
                                PageWidth = image.Width,
                                PageHeight = image.Height
                            };
                            image.Save(outputPath, pdfOptions);
                        }
                    }
                }
                else
                {
                    Console.Error.WriteLine("The loaded file is not a multipage image.");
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
 * 1. When you need to extract each vector page from a CorelDRAW (CDR) document and save them as separate PDF files for printing or distribution.
 * 2. When an automated workflow must convert a multi‑page design file into individual PDFs to upload to a document management system.
 * 3. When a web service receives CDR files and must provide clients with one‑page‑per‑PDF downloads for easier viewing.
 * 4. When generating thumbnails or previews, you first split the CDR into separate PDF pages before rasterizing them.
 * 5. When archiving legacy CDR artwork, converting each page to its own PDF preserves vector quality and simplifies future access.
 */
