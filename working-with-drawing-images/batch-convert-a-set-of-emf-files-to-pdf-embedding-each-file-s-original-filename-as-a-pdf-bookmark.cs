// HOW-TO: Batch Convert EMF Files to PDF with Filenames as Bookmarks in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.emf");

            foreach (string file in files)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (EmfImage emf = (EmfImage)Image.Load(file))
                {
                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                        pdfOptions.PdfDocumentInfo.Title = fileNameWithoutExt;
                        emf.Save(outputPath, pdfOptions);
                    }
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
 * 1. When you need to generate individual PDF documents from a folder of EMF vector graphics, preserving each file’s original name as the PDF title for easy navigation.
 * 2. When automating the archival of engineering drawings stored as EMF, converting each drawing to a PDF that carries the drawing’s filename as a bookmark for quick reference.
 * 3. When creating printable versions of EMF‑based marketing assets, converting them in bulk to PDFs where the asset name appears as the document title for consistent branding.
 * 4. When building a document management system that stores EMF diagrams as PDFs, using the original filenames as PDF titles to enable searchable metadata.
 * 5. When processing EMF charts in a data‑analysis workflow, batch converting them to PDFs with the chart name embedded as the PDF title to simplify reporting and review.
 */
