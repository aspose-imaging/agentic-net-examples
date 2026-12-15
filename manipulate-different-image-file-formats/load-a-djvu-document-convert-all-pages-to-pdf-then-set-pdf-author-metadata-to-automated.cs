// HOW-TO: Convert DjVu Document To Multi‑Page PDF With Author Metadata In C# (Aspose.Imaging for .NET)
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
                var pdfOptions = new PdfOptions();
                pdfOptions.PdfDocumentInfo = new PdfDocumentInfo { Author = "Automated" };
                pdfOptions.MultiPageOptions = new DjvuMultiPageOptions();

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
 * 1. When a developer needs to batch‑convert scanned DjVu archives into searchable multi‑page PDFs while automatically adding an author tag for document tracking.
 * 2. When an application must generate PDF reports from DjVu source files and embed consistent metadata such as the creator name for compliance purposes.
 * 3. When a document management system requires converting user‑uploaded DjVu manuals into PDF format and setting the author field to indicate automated processing.
 * 4. When a workflow automates the migration of legacy DjVu technical drawings into PDF portfolios, ensuring each PDF includes the "Automated" author metadata for audit logs.
 * 5. When a C# service processes incoming DjVu e‑books, converts each page to a single PDF file, and assigns a predefined author value to simplify downstream indexing.
 */
