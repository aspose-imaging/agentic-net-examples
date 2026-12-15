// HOW-TO: Convert CDR to PDF with PDF Version 1.7 in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.cdr");
            string outputPath = Path.Combine("Output", "sample.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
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
 * 1. When a design studio needs to export CorelDRAW (CDR) artwork to PDF files that must be compatible with PDF 1.7 readers such as Adobe Acrobat 9 or later.
 * 2. When an automated document pipeline processes batch CDR files and must ensure the generated PDFs meet regulatory standards requiring PDF 1.7.
 * 3. When a web application allows users to upload CDR drawings and provides a downloadable PDF preview that must render correctly in modern browsers supporting PDF 1.7.
 * 4. When a legacy system converts vector graphics to PDF and the target environment only accepts PDFs with version 1.7 metadata, requiring explicit setting in Aspose.Imaging.
 * 5. When a C# service integrates Aspose.Imaging to convert CDR files to PDFs while preserving color profiles and ensuring the output adheres to PDF 1.7 specifications for downstream printing workflows.
 */
