// HOW-TO: Resize PNG to 1024x768 and Convert to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.png";
                string outputPath = "output/output.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Resize(1024, 768);
                    PdfOptions pdfOptions = new PdfOptions();
                    image.Save(outputPath, pdfOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a web application receives user‑uploaded PNG screenshots and needs to embed them in a printable PDF report at a standard 1024 × 768 size.
 * 2. When an automated workflow must shrink high‑resolution PNG assets to a fixed resolution before converting them to PDF for email attachments.
 * 3. When generating PDF invoices that include product images, the PNGs are resized to 1024 × 768 to ensure consistent layout across devices.
 * 4. When preparing a collection of PNG illustrations for an e‑book, each image is resized and saved directly as a PDF page to simplify pagination.
 * 5. When creating documentation PDFs from PNG diagrams, resizing to 1024 × 768 reduces file size while preserving readability before export.
 */
