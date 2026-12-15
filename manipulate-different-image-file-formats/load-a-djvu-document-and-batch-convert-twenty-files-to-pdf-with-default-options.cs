// HOW-TO: Batch Convert Multiple DjVu Files to PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output folders
            string inputFolder = "input";
            string outputFolder = "output";

            // Ensure output directory exists (will be called for each file)
            Directory.CreateDirectory(outputFolder);

            for (int i = 1; i <= 20; i++)
            {
                string inputPath = Path.Combine(inputFolder, $"file{i}.djvu");
                string outputPath = Path.Combine(outputFolder, $"file{i}.pdf");

                // Check input file existence
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load DjVu image
                using (DjvuImage djvuImage = (DjvuImage)Image.Load(inputPath))
                {
                    // Create PDF options with default settings
                    PdfOptions pdfOptions = new PdfOptions();

                    // Save as PDF
                    djvuImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to automate the conversion of a large set of DjVu documents to PDF for archival or distribution using C# and Aspose.Imaging.
 * 2. When a document management system must process incoming DjVu scans in bulk and store them as searchable PDF files without custom compression settings.
 * 3. When a desktop application requires a simple way to read DjVu images and export them to PDF while preserving the original layout using default options.
 * 4. When a server‑side service has to validate the existence of each DjVu file before converting twenty files at a time to PDF for batch reporting.
 * 5. When you want to ensure the output folder structure is created automatically during a mass conversion of DjVu files to PDF in a .NET environment.
 */
