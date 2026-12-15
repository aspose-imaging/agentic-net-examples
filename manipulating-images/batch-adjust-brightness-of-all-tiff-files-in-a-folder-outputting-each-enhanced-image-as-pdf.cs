// HOW-TO: Batch Increase Brightness of TIFF Images and Convert to PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string extension = Path.GetExtension(inputPath).ToLowerInvariant();
                if (extension != ".tif" && extension != ".tiff")
                {
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
                {
                    foreach (TiffFrame frame in tiffImage.Frames)
                    {
                        tiffImage.ActiveFrame = frame;
                        RasterImage raster = (RasterImage)frame;
                        if (!raster.IsCached)
                        {
                            raster.CacheData();
                        }
                        raster.AdjustBrightness(50);
                    }

                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        tiffImage.Save(outputPath, pdfOptions);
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
 * 1. When a medical imaging system needs to brighten scanned X‑ray TIFF files and archive them as searchable PDFs.
 * 2. When a publishing workflow must enhance the visibility of legacy scanned book pages stored as TIFF before generating PDF e‑books.
 * 3. When an insurance company wants to improve the clarity of claim document scans by adjusting brightness and converting them to PDFs for easy review.
 * 4. When a batch script is required to automatically increase the brightness of multiple TIFF photographs and output each as a PDF portfolio.
 * 5. When a document management solution needs to convert a folder of dark scanned forms into brightened PDFs to improve OCR accuracy.
 */
