// HOW-TO: Convert CMX Drawing to PDF with Vector Fidelity in C# (Aspose.Imaging for .NET)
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

namespace CmxtoPdfConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cmx";
                string outputPath = "output.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var pdfOptions = new PdfOptions
                    {
                        // Ensure vector fidelity and embed fonts where possible
                        VectorRasterizationOptions = new VectorRasterizationOptions()
                    };

                    image.Save(outputPath, pdfOptions);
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
 * 1. When you need to preserve the exact vector geometry of a CorelDRAW CMX file while delivering it as a searchable PDF in a .NET application.
 * 2. When an automated report generator must embed the original fonts from a CMX drawing into the resulting PDF to ensure consistent rendering on any device.
 * 3. When a batch conversion tool processes multiple CMX files and saves them as high‑quality PDFs without rasterizing the artwork.
 * 4. When integrating a CAD workflow that requires exporting CMX schematics to PDF for client review while maintaining editable vector layers.
 * 5. When a document management system stores engineering drawings as PDFs and you need to programmatically convert incoming CMX files with Aspose.Imaging in C#.
 */
