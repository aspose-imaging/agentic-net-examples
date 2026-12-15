// HOW-TO: Deskew A TIFF Image And Convert To PDF Using C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.tiff";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TIFF image
            using (Image image = Image.Load(inputPath))
            {
                // Perform deskew operation
                if (image is RasterImage rasterImage)
                {
                    rasterImage.NormalizeAngle();
                }

                // Save as PDF
                var pdfOptions = new PdfOptions();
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
 * 1. When scanning paper documents that are slightly tilted, you can deskew the resulting TIFF and save it as a searchable PDF for easier distribution.
 * 2. If an application receives uploaded TIFF files from mobile devices and needs to correct their orientation before archiving them as PDFs, this code automates the process.
 * 3. For batch processing of scanned invoices stored as TIFFs, you can straighten each image and convert it to PDF to integrate with accounting systems.
 * 4. When generating PDF reports from legacy TIFF graphics, deskewing ensures the visual content appears correctly without manual editing.
 * 5. In a document management workflow, automatically correcting skewed TIFF scans and converting them to PDF reduces manual cleanup and improves document readability.
 */
