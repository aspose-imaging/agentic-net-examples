// HOW-TO: Convert DjVu Document to Multi‑Page PDF in C# (Aspose.Imaging for .NET)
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

namespace DjvuToPdfExport
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output paths
                string inputPath = "input.djvu";
                string outputPath = "output.pdf";

                // Validate input file existence
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                // Load DjVu document
                using (DjvuImage djvuImage = (DjvuImage)Image.Load(inputPath))
                {
                    // Prepare PDF export options
                    PdfOptions pdfOptions = new PdfOptions();

                    // Export all pages to a single PDF preserving layout
                    djvuImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to archive scanned books stored as DjVu files into a searchable PDF portfolio while keeping the original page layout.
 * 2. When a web application must convert user‑uploaded DjVu manuals into a single PDF for easy viewing on browsers and mobile devices.
 * 3. When a document‑management system requires batch conversion of multi‑page DjVu reports into PDF format for compliance and printing.
 * 4. When integrating Aspose.Imaging in a C# service to transform DjVu technical drawings into PDF documents without losing visual fidelity.
 * 5. When automating the migration of legacy DjVu archives to PDF to consolidate files and simplify distribution to non‑DjVu users.
 */
