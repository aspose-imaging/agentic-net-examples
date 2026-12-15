// HOW-TO: Render EPS to High Quality PSD with AntiAlias and Convert to PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\source.eps";
            string psdPath = "Output\\result.psd";
            string pdfPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(psdPath));
            Directory.CreateDirectory(Path.GetDirectoryName(pdfPath));

            using (Image image = Image.Load(inputPath))
            {
                PsdOptions psdOptions = new PsdOptions();
                psdOptions.Source = new FileCreateSource(psdPath, false);
                psdOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = image.Width,
                    PageHeight = image.Height,
                    SmoothingMode = SmoothingMode.AntiAlias,
                    TextRenderingHint = TextRenderingHint.SingleBitPerPixel
                };
                image.Save(psdPath, psdOptions);
            }

            using (Image psdImage = Image.Load(psdPath))
            {
                PdfOptions pdfOptions = new PdfOptions();
                pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                psdImage.Save(pdfPath, pdfOptions);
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
 * 1. When you need to convert vector EPS artwork into a rasterized PSD with anti‑alias smoothing for precise editing before delivering a PDF to clients.
 * 2. When a printing workflow requires high‑quality PSD files from EPS sources while preserving text clarity using specific rendering hints.
 * 3. When automating batch processing of EPS designs to generate PDF proofs that retain the visual fidelity of the original vectors.
 * 4. When integrating Aspose.Imaging in a C# application to transform EPS logos into layered PSD files with smooth edges and then export them as PDFs for cross‑platform sharing.
 * 5. When you must ensure that text in converted images is rendered with single‑bit per pixel accuracy to meet strict publishing standards before PDF generation.
 */
