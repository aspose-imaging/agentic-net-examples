// HOW-TO: How To Deskew TIFF Images And Save As PDF In C# (Aspose.Imaging for .NET)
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
            // Hardcoded paths
            string inputFolder = @"C:\InputTiffFolder";
            string outputFolder = @"C:\OutputPdfFolder";

            // Ensure output root exists
            Directory.CreateDirectory(outputFolder);

            // Optional: set metered license (replace with real keys)
            // var license = new Aspose.Imaging.License();
            // license.SetMeteredKey("publicKey", "privateKey");

            string[] files = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);
            foreach (string inputPath in files)
            {
                string ext = Path.GetExtension(inputPath).ToLowerInvariant();
                if (ext != ".tif" && ext != ".tiff")
                    continue;

                // Input file existence check
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    // Deskew the image
                    image.NormalizeAngle();

                    // Prepare output path
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".pdf";
                    string outputPath = Path.Combine(outputFolder, outputFileName);

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Save as PDF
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

/*
 * Real-World Use Cases:
 * 1. When you receive scanned TIFF documents that are slightly rotated and need to be corrected before archiving them as searchable PDFs.
 * 2. When a batch of faxed TIFF files must be straightened automatically and converted to PDF for integration into a document management system.
 * 3. When a medical imaging workflow requires deskewing scanned X‑ray TIFFs and exporting them as PDF reports for patient records.
 * 4. When a legal office wants to normalize the orientation of scanned contracts in TIFF format and store them as PDF files for easy viewing.
 * 5. When an automated nightly job must process a folder of TIFF scans, deskew each image, and generate PDF versions for downstream processing.
 */
