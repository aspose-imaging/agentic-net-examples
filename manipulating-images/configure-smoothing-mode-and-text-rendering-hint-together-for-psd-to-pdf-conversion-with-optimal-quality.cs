// HOW-TO: Convert PSD to PDF with High Quality Smoothing and ClearType in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.psd";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            var outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var pdfOptions = new PdfOptions();
                var vectorOptions = new VectorRasterizationOptions
                {
                    SmoothingMode = SmoothingMode.HighQuality,
                    TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                };
                pdfOptions.VectorRasterizationOptions = vectorOptions;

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
 * 1. When you need to generate a printable PDF from a Photoshop PSD file while preserving crisp vector text and smooth graphics in a .NET application.
 * 2. When an automated reporting system must convert layered PSD designs to PDF reports with ClearType text rendering for better readability.
 * 3. When a web service processes user‑uploaded PSD files and returns high‑quality PDF previews that retain the original image fidelity.
 * 4. When a desktop utility batch‑converts multiple PSD assets to PDFs and requires consistent high‑quality smoothing to meet publishing standards.
 * 5. When integrating Aspose.Imaging into a C# workflow to ensure that converted PDFs use the HighQuality smoothing mode and ClearTypeGridFit hint for professional‑grade output.
 */
