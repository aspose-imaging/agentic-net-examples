// HOW-TO: Apply Median Filter to Multiple Images and Save as PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.ImageFilters.FilterOptions;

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

            files.AsParallel().ForAll(file =>
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                try
                {
                    using (Image image = Image.Load(file))
                    {
                        if (image is RasterImage raster)
                        {
                            raster.Filter(raster.Bounds, new MedianFilterOptions(3));
                            using (PdfOptions pdfOptions = new PdfOptions())
                            {
                                raster.Save(outputPath, pdfOptions);
                            }
                        }
                        else
                        {
                            Console.Error.WriteLine($"Skipping non-raster image: {file}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing {file}: {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑process a folder of scanned photos, remove salt‑and‑pepper noise with a median filter, and deliver each cleaned image as a PDF to users.
 * 2. When a medical imaging system must denoise multiple raster X‑ray files in parallel before archiving them as PDF reports.
 * 3. When a web API receives many uploaded JPEG or PNG files, applies noise reduction concurrently, and streams the resulting PDFs back to the client.
 * 4. When a document management workflow requires converting noisy satellite or aerial raster images into searchable PDF documents after smoothing.
 * 5. When an automated reporting tool has to generate PDF brochures from a collection of noisy product images while improving visual quality with a median filter.
 */
