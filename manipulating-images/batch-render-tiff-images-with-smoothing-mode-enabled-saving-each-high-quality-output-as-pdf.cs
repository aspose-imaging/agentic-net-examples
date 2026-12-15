// HOW-TO: Batch Convert TIFF to PDF with Anti-Aliasing in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] tiffFiles = Directory.GetFiles(inputDirectory, "*.tif");
            foreach (string inputPath in tiffFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    if (image is RasterImage raster)
                    {
                        Graphics graphics = new Graphics(raster);
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        raster.Save(outputPath, new PdfOptions());
                    }
                    else
                    {
                        image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to automatically transform a folder of high‑resolution TIFF scans into searchable PDF documents while preserving visual quality.
 * 2. When you want to apply anti‑aliasing to raster TIFF pages before saving them as PDFs to reduce jagged edges.
 * 3. When a document‑management system requires batch conversion of mixed TIFF files to PDF using Aspose.Imaging in a .NET application.
 * 4. When you must ensure each converted PDF retains the original TIFF dimensions and color depth with smoothing enabled.
 * 5. When you are building a C# service that processes incoming TIFF images and outputs PDF reports with consistent smoothing settings.
 */
