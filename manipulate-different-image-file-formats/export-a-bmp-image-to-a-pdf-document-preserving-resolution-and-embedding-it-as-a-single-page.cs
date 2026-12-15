// HOW-TO: Convert BMP Image to Single-Page PDF in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        string inputPath = "input.bmp";
        string outputPath = "output\\output.pdf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pdfOptions = new PdfOptions();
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
 * 1. When you need to embed a high‑resolution BMP diagram into a PDF report as a single page for easy distribution.
 * 2. When an application must batch‑convert scanned BMP files into PDF documents while preserving original dimensions.
 * 3. When a desktop tool generates product mock‑ups in BMP and must export them to PDF for client review without losing quality.
 * 4. When a legacy system stores graphics as BMP and you need to create printable PDF invoices that include those images.
 * 5. When a document‑management workflow requires converting user‑uploaded BMP logos into PDF assets for consistent branding.
 */
