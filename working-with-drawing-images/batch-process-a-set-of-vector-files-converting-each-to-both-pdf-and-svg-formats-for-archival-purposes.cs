// HOW-TO: Batch Convert SVG EMF CDR Files To PDF And SVG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace VectorBatchConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded list of vector files to process
                var inputFiles = new[]
                {
                    "input/vector1.svg",
                    "input/vector2.emf",
                    "input/vector3.cdr"
                };

                foreach (var inputPath in inputFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    using (var image = Image.Load(inputPath))
                    {
                        // Convert to PDF
                        var pdfFileName = Path.GetFileNameWithoutExtension(inputPath) + ".pdf";
                        var pdfOutputPath = Path.Combine("output/pdf", pdfFileName);
                        Directory.CreateDirectory(Path.GetDirectoryName(pdfOutputPath));
                        var pdfOptions = new PdfOptions();
                        image.Save(pdfOutputPath, pdfOptions);

                        // Convert to SVG
                        var svgFileName = Path.GetFileNameWithoutExtension(inputPath) + ".svg";
                        var svgOutputPath = Path.Combine("output/svg", svgFileName);
                        Directory.CreateDirectory(Path.GetDirectoryName(svgOutputPath));
                        var svgOptions = new SvgOptions();
                        image.Save(svgOutputPath, svgOptions);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a developer needs to archive a collection of vector graphics by saving them as PDF for universal viewing and as SVG for future editing.
 * 2. When an application must automatically generate PDF reports from various vector source formats like SVG, EMF, or CDR in a batch process.
 * 3. When a migration script has to preserve original artwork while providing web‑friendly SVG copies alongside printable PDFs.
 * 4. When a build pipeline requires converting design assets into PDF for documentation and SVG for responsive web rendering without manual intervention.
 * 5. When a service needs to validate the existence of vector files and create consistent output folders for both PDF and SVG versions in C#.
 */
