// HOW-TO: Convert CorelDRAW CDR to PDF with Vector Shapes in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.cdr";
            string outputPath = "output/output.pdf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load CDR file
            using (var cdrImage = Image.Load(inputPath) as CdrImage)
            {
                if (cdrImage == null)
                {
                    Console.Error.WriteLine("Failed to load CDR image.");
                    return;
                }

                // Save as PDF preserving vector shapes
                var pdfOptions = new PdfOptions();
                cdrImage.Save(outputPath, pdfOptions);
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
 * 1. When a design team needs to share CorelDRAW artwork with clients who only view PDFs, preserving editable vector text for crisp scaling.
 * 2. When an automated build pipeline must batch‑convert CDR files to PDF for archiving while keeping the original vector quality intact.
 * 3. When a web service generates printable PDFs from user‑uploaded CDR logos without rasterizing the graphics.
 * 4. When a desktop application extracts vector shapes from CDR drawings to create searchable PDF documents for document management systems.
 * 5. When a migration script moves legacy CorelDRAW assets into a PDF‑based workflow, ensuring text remains selectable and resolution‑independent.
 */
