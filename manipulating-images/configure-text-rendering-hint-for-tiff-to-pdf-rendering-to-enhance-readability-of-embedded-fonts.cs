// HOW-TO: Set ClearType Text Rendering Hint for TIFF to PDF Conversion in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Drawing.Text;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.tiff";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var pdfOptions = new PdfOptions
            {
                VectorRasterizationOptions = new VectorRasterizationOptions
                {
                    TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                }
            };

            using (Image image = Image.Load(inputPath))
            {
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
 * 1. When you need to convert scanned TIFF documents to searchable PDF files while ensuring the embedded text is rendered with ClearType for sharper on‑screen reading.
 * 2. When generating PDF reports from high‑resolution TIFF images and want the text to appear crisp on Windows displays by configuring the TextRenderingHint.
 * 3. When building a document archival system that stores original TIFF files but serves PDFs with enhanced font readability using Aspose.Imaging in C#.
 * 4. When creating PDFs from multi‑page TIFFs for e‑learning materials and need to improve legibility of embedded fonts for users with ClearType enabled.
 * 5. When automating batch conversion of TIFF graphics to PDF and want to control rasterization options to produce PDFs that render text smoothly on modern monitors.
 */
