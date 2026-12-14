// HOW-TO: Convert OTG to PDF with Custom Page Size in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.otg";
            string outputPath = "Output\\sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (PdfOptions pdfOptions = new PdfOptions())
            {
                pdfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = 595,   // custom width in points
                    PageHeight = 842   // custom height in points
                };
                pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();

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
 * 1. When you need to generate printable PDF reports from OTG vector graphics while enforcing a specific A4 page dimension.
 * 2. When an application must batch‑convert OTG design files to PDF for archiving, ensuring each PDF uses a predefined page width and height.
 * 3. When integrating Aspose.Imaging into a C# service that receives OTG files and returns PDFs sized to match a custom layout for downstream publishing.
 * 4. When creating PDFs from OTG images for a web portal that requires a white background and exact page size to align with existing templates.
 * 5. When automating document workflows that involve converting OTG files to PDF with precise dimensions to meet regulatory or printing specifications.
 */
