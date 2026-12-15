// HOW-TO: Batch Convert SVG Files to PDF with Description Metadata in C# (Aspose.Imaging for .NET)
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

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.svg");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                string description = "";
                try
                {
                    string svgContent = File.ReadAllText(inputPath);
                    int start = svgContent.IndexOf("<desc>", StringComparison.OrdinalIgnoreCase);
                    int end = svgContent.IndexOf("</desc>", StringComparison.OrdinalIgnoreCase);
                    if (start != -1 && end != -1 && end > start)
                    {
                        start += "<desc>".Length;
                        description = svgContent.Substring(start, end - start).Trim();
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error reading description from {inputPath}: {ex.Message}");
                }

                using (Image image = Image.Load(inputPath))
                {
                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                        if (!string.IsNullOrEmpty(description))
                        {
                            pdfOptions.PdfDocumentInfo.Title = description;
                        }

                        image.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate printable PDFs from a collection of SVG illustrations while preserving each image’s <desc> tag as searchable PDF metadata for a product catalog.
 * 2. When an automated build process must convert design assets stored as SVG into PDF documents and embed their descriptions for compliance reporting.
 * 3. When a web service has to batch‑process user‑uploaded SVG icons into PDF brochures, adding the icon’s description to the PDF’s metadata for SEO indexing.
 * 4. When a desktop application must export a library of vector graphics to PDF and retain the original SVG descriptions for later retrieval in a document management system.
 * 5. When a migration script moves SVG artwork to PDF format and needs to keep the embedded description for archival and cataloging purposes.
 */
