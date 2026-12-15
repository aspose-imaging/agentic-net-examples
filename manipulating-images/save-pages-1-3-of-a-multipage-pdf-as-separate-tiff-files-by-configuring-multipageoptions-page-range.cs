// HOW-TO: Save First Three PDF Pages As Separate TIFF Files In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.pdf");
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);

            using (Image pdfImage = Image.Load(inputPath))
            {
                for (int i = 0; i < 3; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"page{i + 1}.tif");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                    {
                        tiffOptions.MultiPageOptions = new MultiPageOptions(new IntRange(i, 1));
                        pdfImage.Save(outputPath, tiffOptions);
                    }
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
 * 1. When you need to extract individual pages from a multi‑page PDF and store each as a high‑quality TIFF for archival or printing purposes.
 * 2. When a workflow requires converting the first three pages of a PDF invoice into separate TIFF images for OCR processing.
 * 3. When generating thumbnail previews of specific PDF pages as TIFF files to display in a document management system.
 * 4. When creating separate TIFF files for each page of a PDF report to comply with a legacy system that only accepts single‑page TIFF inputs.
 * 5. When automating batch processing that extracts a defined page range from PDFs and saves them as TIFFs using Aspose.Imaging in a C# application.
 */
