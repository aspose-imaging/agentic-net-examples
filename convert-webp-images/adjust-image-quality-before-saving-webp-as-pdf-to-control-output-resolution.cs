// HOW-TO: Adjust WebP Quality and Convert to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "input.webp");
            string outputPath = Path.Combine("Output", "output.pdf");
            string tempWebPPath = Path.Combine("Output", "temp.webp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempWebPPath));

            // Load original WebP and re-encode with desired quality
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                var webpOptions = new WebPOptions
                {
                    Quality = 80,
                    Lossless = false
                };
                image.Save(tempWebPPath, webpOptions);
            }

            // Load the re-encoded WebP and save as PDF
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(tempWebPPath))
            {
                var pdfOptions = new PdfOptions();
                image.Save(outputPath, pdfOptions);
            }

            // Cleanup temporary file
            if (File.Exists(tempWebPPath))
            {
                File.Delete(tempWebPPath);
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
 * 1. When you need to reduce the file size of a WebP image before embedding it in a PDF report.
 * 2. When you must ensure consistent visual quality of WebP graphics across different PDF viewers.
 * 3. When generating PDF invoices that include product photos stored as WebP and you want to control resolution.
 * 4. When creating e‑books that combine WebP illustrations with text and need to balance quality and PDF size.
 * 5. When automating a batch process that converts user‑uploaded WebP images to PDFs with a specific compression level.
 */
