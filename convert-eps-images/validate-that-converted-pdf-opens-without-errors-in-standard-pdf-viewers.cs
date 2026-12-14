// HOW-TO: Convert EPS Files to PDF and Verify Output in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.eps");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        pdfOptions.PdfDocumentInfo = new Aspose.Imaging.FileFormats.Pdf.PdfDocumentInfo();
                        image.Save(outputPath, pdfOptions);
                    }
                }

                if (!File.Exists(outputPath))
                {
                    Console.Error.WriteLine($"Failed to create PDF: {outputPath}");
                    return;
                }

                using (Image pdfImage = Image.Load(outputPath))
                {
                    if (pdfImage.Width > 0 && pdfImage.Height > 0)
                    {
                        Console.WriteLine($"Successfully validated PDF: {outputPath}");
                    }
                    else
                    {
                        Console.Error.WriteLine($"Invalid PDF content: {outputPath}");
                    }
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
 * 1. When you need to batch‑convert a folder of EPS graphics to PDF for archival or printing while ensuring each PDF is successfully created.
 * 2. When an automated workflow must generate PDF reports from vector EPS assets and confirm the files exist before further processing.
 * 3. When a desktop application requires on‑the‑fly conversion of user‑uploaded EPS files to PDF and needs to validate the conversion succeeded.
 * 4. When a server‑side service processes incoming EPS files, saves them as PDFs, and must detect any conversion failures early.
 * 5. When integrating Aspose.Imaging into a CI pipeline to test that EPS‑to‑PDF conversions produce usable PDFs for downstream tools.
 */
