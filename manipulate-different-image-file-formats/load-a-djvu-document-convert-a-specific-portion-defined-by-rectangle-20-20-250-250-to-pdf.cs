// HOW-TO: Convert DjVu Page Portion To PDF Using Rectangle In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.djvu";
            string outputPath = "Output\\portion.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.FileFormats.Djvu.DjvuImage djvuImage = (Aspose.Imaging.FileFormats.Djvu.DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.Rectangle rect = new Aspose.Imaging.Rectangle(20, 20, 250, 250);

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    pdfOptions.MultiPageOptions = new DjvuMultiPageOptions(0, rect);
                    djvuImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract a specific region of a scanned DjVu document and save it as a PDF for sharing or printing.
 * 2. When you want to generate a PDF preview of a selected area of a multi‑page DjVu file in a C# application.
 * 3. When you are building a document‑processing pipeline that isolates a diagram or chart from a DjVu source and converts it to PDF for archival.
 * 4. When you need to programmatically create a PDF containing only the relevant portion of a large DjVu file to reduce file size and improve load times.
 * 5. When you are developing a .NET service that converts user‑selected rectangular sections of DjVu manuals into PDF snippets for on‑demand viewing.
 */
