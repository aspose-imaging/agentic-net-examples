// HOW-TO: Convert JPEG to PDF and Verify Output File in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new PdfOptions();
                image.Save(outputPath, options);
            }

            if (File.Exists(outputPath))
            {
                Console.WriteLine("PDF created successfully.");
            }
            else
            {
                Console.Error.WriteLine($"Failed to create PDF: {outputPath}");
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
 * 1. When you need to generate a PDF report from user‑uploaded JPEG images and confirm the file was created before sending it to downstream services.
 * 2. When an automated batch process must convert scanned JPEG photos to PDF archives while ensuring each PDF exists to avoid missing documents.
 * 3. When a web application creates printable PDFs from product photos and must validate the output before returning a download link.
 * 4. When a desktop utility converts camera‑captured JPEG files to PDF portfolios and needs to log a failure if the PDF file is not written.
 * 5. When a CI/CD pipeline validates that image‑to‑PDF conversion using Aspose.Imaging succeeds by checking the generated PDF file on disk.
 */
