// HOW-TO: Batch Convert CorelDRAW CDR Files to PDF in C# (Aspose.Imaging for .NET)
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

namespace CdrToPdfBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = "input";
                string outputFolder = "output";

                string[] cdrFiles = Directory.GetFiles(inputFolder, "*.cdr");

                foreach (string inputPath in cdrFiles)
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
                        var pdfOptions = new PdfOptions();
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
}

/*
 * Real-World Use Cases:
 * 1. When a company needs to automatically transform a folder of CorelDRAW (.cdr) design files into PDF documents for distribution or printing.
 * 2. When a developer wants to integrate a batch conversion step into a build pipeline that prepares graphic assets for client delivery.
 * 3. When an archival system must migrate legacy CDR drawings to PDF format to ensure long‑term accessibility without manual intervention.
 * 4. When a web application must generate PDF previews of uploaded CDR files on the fly for user review.
 * 5. When a document management workflow requires converting multiple CDR files to PDF before indexing them in a searchable repository.
 */
