// HOW-TO: Convert EMF Files to PDF with Date Header in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "InputEmf";
            string outputDir = "OutputPdf";

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            string[] emfFiles = Directory.GetFiles(inputDir, "*.emf");
            foreach (string emfPath in emfFiles)
            {
                if (!File.Exists(emfPath))
                {
                    Console.Error.WriteLine($"File not found: {emfPath}");
                    return;
                }

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(emfPath))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(image);
                    string headerText = $"Converted on {DateTime.Now:yyyy-MM-dd}";
                    Aspose.Imaging.Font font = new Aspose.Imaging.Font("Arial", 24);
                    using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.Black))
                    {
                        graphics.DrawString(headerText, font, brush, new Aspose.Imaging.PointF(10, 10));
                    }

                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(emfPath) + ".pdf");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to batch‑convert a set of Windows Metafile (EMF) diagrams into PDF reports and include the conversion date on each page.
 * 2. When generating archival PDFs from engineering drawings stored as EMF files and you want a timestamp header to track when the PDFs were created.
 * 3. When automating the production of printable invoices that originate as EMF graphics and require a consistent date header for compliance purposes.
 * 4. When building a document‑generation service that receives EMF assets, converts them to PDF, and adds a “Converted on” label for audit trails.
 * 5. When creating a PDF portfolio of marketing assets originally saved as EMF and you need to display the conversion date on every page for version control.
 */
