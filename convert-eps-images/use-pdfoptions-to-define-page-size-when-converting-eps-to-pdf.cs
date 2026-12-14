// HOW-TO: Convert EPS to PDF with Custom Page Size Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Eps;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.eps";
            string outputPath = "Output\\sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    pdfOptions.PageSize = new SizeF(epsImage.Width, epsImage.Height);
                    epsImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a PDF from an EPS logo while keeping the original width and height for precise layout in a printed brochure.
 * 2. When a web application must convert user‑uploaded EPS artwork to PDF files with matching page dimensions for accurate preview.
 * 3. When automating a document workflow that requires EPS diagrams to be embedded in PDFs without scaling distortion.
 * 4. When creating a batch job that processes a folder of EPS files and saves each as a PDF with a page size equal to the image size.
 * 5. When integrating Aspose.Imaging into a C# service that converts vector EPS files to PDF for archival while preserving the exact page size.
 */
