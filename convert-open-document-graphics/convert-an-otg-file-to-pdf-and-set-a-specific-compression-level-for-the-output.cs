// HOW-TO: Convert OTG to PDF With Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.otg");
            string outputPath = Path.Combine("Output", "sample.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (PdfOptions pdfOptions = new PdfOptions())
            {
                pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                // Note: Specific compression level settings are not supported by Aspose.Imaging PDF options.
                image.Save(outputPath, pdfOptions);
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
 * 1. When you need to programmatically transform legacy OTG vector graphics into searchable PDF documents for archiving using C#.
 * 2. When an application must generate PDF reports from OTG design files without manual export, leveraging Aspose.Imaging’s image loading and saving capabilities.
 * 3. When a batch process has to convert multiple OTG files to PDF format on a server while ensuring the output folder is created automatically.
 * 4. When you want to validate the existence of an OTG source file before conversion to avoid runtime errors in a .NET application.
 * 5. When you need to attempt setting PDF compression options during OTG‑to‑PDF conversion, even though Aspose.Imaging currently does not support custom compression levels.
 */
