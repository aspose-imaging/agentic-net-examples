// HOW-TO: Resize JPEG to 1200 Pixels Wide and Export PDF Using C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = 1200;
                int newHeight = (int)(image.Height * (newWidth / (double)image.Width));

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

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
 * 1. When a web application must resize uploaded JPEGs to a 1200‑pixel width, keep the aspect ratio, and serve them as PDF files for faster browser rendering.
 * 2. When an e‑commerce platform needs to generate product brochures by converting product photos into uniformly sized PDFs using C#.
 * 3. When a digital archiving tool has to batch‑process scanned images, scaling each to 1200 px wide and saving them as PDFs for consistent viewing.
 * 4. When a content management system requires automatic image resizing and PDF export to embed images in reports without distortion.
 * 5. When a developer wants to automate the creation of printable PDFs from user‑uploaded images while ensuring a maximum width of 1200 px.
 */
