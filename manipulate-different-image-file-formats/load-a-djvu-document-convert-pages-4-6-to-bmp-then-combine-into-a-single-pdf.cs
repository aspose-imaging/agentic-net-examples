// HOW-TO: Extract DjVu Pages 4 to 6 as BMP and Merge into PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.djvu";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string bmpPath4 = "Output/page4.bmp";
            string bmpPath5 = "Output/page5.bmp";
            string bmpPath6 = "Output/page6.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(bmpPath4));
            Directory.CreateDirectory(Path.GetDirectoryName(bmpPath5));
            Directory.CreateDirectory(Path.GetDirectoryName(bmpPath6));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                for (int i = 3; i <= 5; i++)
                {
                    string bmpPath = i == 3 ? bmpPath4 : i == 4 ? bmpPath5 : bmpPath6;
                    BmpOptions bmpOptions = new BmpOptions();
                    bmpOptions.MultiPageOptions = new DjvuMultiPageOptions(i);
                    djvu.Save(bmpPath, bmpOptions);
                }
            }

            string pdfPath = "Output/combined.pdf";
            Directory.CreateDirectory(Path.GetDirectoryName(pdfPath));

            using (Image firstBmp = Image.Load(bmpPath4))
            {
                PdfOptions pdfOptions = new PdfOptions();
                pdfOptions.MultiPageOptions = new MultiPageOptions(new string[] { bmpPath4, bmpPath5, bmpPath6 });
                firstBmp.Save(pdfPath, pdfOptions);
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
 * 1. When a developer needs to extract specific pages from a multi‑page DjVu document, convert them to high‑resolution BMP images for archival or further processing, and then bundle those pages into a single PDF report.
 * 2. When an application must generate printable PDFs from selected DjVu pages by first converting them to lossless BMP files to preserve image quality before PDF creation.
 * 3. When a workflow requires converting scanned DjVu pages (e.g., pages 4‑6) to BMP for OCR preprocessing and then delivering the OCR‑ready pages as a combined PDF to end users.
 * 4. When a document management system needs to isolate a range of DjVu pages, store them as BMP thumbnails, and provide a consolidated PDF for easy sharing or download.
 * 5. When a developer wants to automate the extraction of particular DjVu pages, save them as BMP assets for graphic editing, and finally create a single PDF portfolio containing those edited pages.
 */
