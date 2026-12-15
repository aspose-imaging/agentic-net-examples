// HOW-TO: How To Convert EPS To PDF And Verify Output In C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/sample.pdf";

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

            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine("EPS to PDF conversion succeeded.");
            }
            else
            {
                Console.Error.WriteLine("Conversion failed: output file not created or empty.");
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
 * 1. When a developer needs to programmatically transform vector EPS artwork into a PDF document for printing or distribution while ensuring the conversion succeeded.
 * 2. When an automated build pipeline must include a test that confirms EPS files are correctly rendered as PDFs using Aspose.Imaging in a .NET application.
 * 3. When a web service receives user‑uploaded EPS files and must convert them to PDF on the server, checking that the generated file is not empty before returning it.
 * 4. When migrating legacy design assets stored as EPS to a PDF‑based workflow and the migration script must validate each conversion step in C#.
 * 5. When creating unit tests for a graphics library that require loading an EPS image, saving it as PDF, and asserting the output file exists and has content.
 */
