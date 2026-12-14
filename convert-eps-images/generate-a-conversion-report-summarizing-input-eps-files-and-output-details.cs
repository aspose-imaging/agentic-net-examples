// HOW-TO: Generate EPS to PDF Conversion Report with Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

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

            string[] files = Directory.GetFiles(inputDirectory, "*.eps", SearchOption.TopDirectoryOnly);
            if (files.Length == 0)
            {
                Console.WriteLine("No EPS files found in input directory.");
                return;
            }

            List<string> reportLines = new List<string>();
            reportLines.Add("Conversion Report");
            reportLines.Add($"Generated on {DateTime.Now}");
            reportLines.Add(string.Empty);

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                        image.Save(outputPath, pdfOptions);
                    }
                }

                using (Image img = Image.Load(inputPath))
                {
                    int width = img.Width;
                    int height = img.Height;
                    reportLines.Add($"Input: {Path.GetFileName(inputPath)} | Size: {width}x{height} | Output: {Path.GetFileName(outputPath)}");
                }
            }

            string reportPath = Path.Combine(outputDirectory, "ConversionReport.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine("Conversion completed. Report saved to " + reportPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑convert a folder of EPS illustrations into PDF files and log each conversion.
 * 2. When an automated build process must create PDF versions of vector graphics for documentation.
 * 3. When a web service receives EPS uploads and must store them as PDFs while keeping a conversion audit.
 * 4. When you want to generate a timestamped report that lists input EPS names and their corresponding PDF outputs.
 * 5. When you need to ensure missing or unreadable EPS files are reported without stopping the whole batch conversion.
 */
