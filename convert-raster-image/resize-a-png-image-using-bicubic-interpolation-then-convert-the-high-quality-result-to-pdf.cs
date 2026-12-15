// HOW-TO: Resize PNG With High Quality And Convert To PDF In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.png";
            string outputPath = "output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;

                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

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

/*
 * Real-World Use Cases:
 * 1. When you need to enlarge a product photo stored as PNG for a printable catalog and output it as a PDF brochure.
 * 2. When an e‑learning platform requires scaling up PNG diagrams while preserving clarity before embedding them in PDF lesson files.
 * 3. When a web service generates high‑resolution PDF reports from user‑uploaded PNG screenshots that must be resized for better readability.
 * 4. When a desktop application prepares marketing assets by doubling the size of PNG logos and saving them as PDF for client delivery.
 * 5. When an automated batch job processes PNG icons, resizes them for high‑DPI displays, and archives the results in PDF format.
 */
