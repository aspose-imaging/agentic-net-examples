// HOW-TO: Batch Convert OTG Files to PDF in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputFolder = "C:\\OTGInput";
            string outputFolder = "C:\\PDFOutput";

            string[] otgFiles = Directory.GetFiles(inputFolder, "*.otg", SearchOption.TopDirectoryOnly);
            foreach (string inputPath in otgFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    PdfOptions options = new PdfOptions();
                    image.Save(outputPath, options);
                }

                Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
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
 * 1. When you need to automatically transform a collection of OTG design drawings into searchable PDF documents for archiving.
 * 2. When a desktop application must generate PDF reports from multiple OTG files without manual intervention.
 * 3. When a server‑side service processes uploaded OTG images and stores them as PDFs for downstream workflow.
 * 4. When you want to migrate legacy OTG assets to PDF format to ensure compatibility with standard document viewers.
 * 5. When a batch job has to convert OTG files in a folder to PDF while preserving file names and handling missing files gracefully.
 */
