// HOW-TO: Resize EPS to 2000px Width and Save as PDF/A-1b in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.eps");
            string outputPath = Path.Combine("Output", "output.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                int newWidth = 2000;
                int newHeight = (int)Math.Round((double)epsImage.Height * newWidth / epsImage.Width);
                epsImage.Resize(newWidth, newHeight);

                var pdfOptions = new PdfOptions
                {
                    PdfCoreOptions = new PdfCoreOptions
                    {
                        PdfCompliance = PdfComplianceVersion.PdfA1b
                    }
                };

                epsImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to reduce a large EPS illustration to a fixed 2000‑pixel width before embedding it in a PDF/A‑1b compliant document for archival.
 * 2. When a printing workflow requires converting vector EPS artwork to a PDF/A‑1b file with a specific pixel width to meet size constraints of a publishing platform.
 * 3. When generating PDF reports that must include resized EPS graphics while ensuring the output meets PDF/A‑1b compliance for legal or regulatory purposes.
 * 4. When automating batch processing of EPS logos to a uniform width of 2000 pixels and saving them as PDF/A‑1b files for consistent branding across digital assets.
 * 5. When a web service needs to accept EPS uploads, resize them to a standard width, and return PDF/A‑1b files for downstream document management systems.
 */
