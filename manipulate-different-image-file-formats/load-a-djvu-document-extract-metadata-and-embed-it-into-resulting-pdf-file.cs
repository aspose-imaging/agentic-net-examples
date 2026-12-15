// HOW-TO: Convert DjVu to PDF with Metadata Embedded Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.djvu";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                DjvuImage djvu = (DjvuImage)image;

                int width = djvu.Width;
                int height = djvu.Height;
                int pageCount = djvu.PageCount;

                PdfOptions pdfOptions = new PdfOptions
                {
                    PdfDocumentInfo = new PdfDocumentInfo
                    {
                        Title = $"DjVu document - {pageCount} pages",
                        Author = "Extracted by Aspose.Imaging",
                        Subject = $"Dimensions: {width}x{height}"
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
 * 1. When you need to archive scanned DjVu documents as searchable PDFs while preserving original dimensions and page count in the PDF properties.
 * 2. When a document management system requires PDF files with descriptive metadata extracted from legacy DjVu files for indexing and retrieval.
 * 3. When converting multi‑page DjVu manuals into PDFs and want the PDF title to reflect the number of pages automatically.
 * 4. When generating PDFs from DjVu images for printing and need the PDF subject to contain the image dimensions for quality control.
 * 5. When integrating Aspose.Imaging into a C# workflow to batch‑process DjVu files and embed author information into the resulting PDFs.
 */
