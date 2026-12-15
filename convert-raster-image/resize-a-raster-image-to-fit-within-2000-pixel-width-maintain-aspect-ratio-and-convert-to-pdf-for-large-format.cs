// HOW-TO: Resize Image to 2000px Width and Convert to PDF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.png";
            string outputPath = "Output\\sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = image.Width;
                int newHeight = image.Height;

                if (image.Width > 2000)
                {
                    newWidth = 2000;
                    newHeight = (int)(image.Height * (2000.0 / image.Width));
                    image.Resize(newWidth, newHeight);
                }

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    image.Save(outputPath, pdfOptions);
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
 * 1. When a developer needs to downsize a high‑resolution PNG for a 200‑inch banner while preserving aspect ratio before generating a PDF for print‑ready output.
 * 2. When an e‑commerce platform must automatically shrink product photos to a maximum width of 2000 pixels and bundle them into a PDF catalog for offline viewing.
 * 3. When a document management system converts user‑uploaded raster scans into PDFs, ensuring the images fit within printer limits without distortion.
 * 4. When a marketing automation tool prepares large‑format posters by resizing source images and exporting them as PDFs for professional printing services.
 * 5. When a desktop application offers a “Print to PDF” feature that first scales any raster image to a safe width for large‑format printers to avoid memory overload.
 */
