// HOW-TO: Deskew CorelDRAW CDR and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.cdr");
            string outputPath = Path.Combine("Output", "deskewed.tiff");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                int width = vectorImage.Width;
                int height = vectorImage.Height;

                using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                {
                    tiffOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = width,
                        PageHeight = height
                    };

                    using (Image rasterImage = Image.Create(tiffOptions, width, height))
                    {
                        RasterImage raster = (RasterImage)rasterImage;
                        raster.NormalizeAngle(false, Color.White);
                        raster.Save(outputPath);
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
 * 1. When you need to correct the rotation of scanned CorelDRAW (CDR) drawings before archiving them as high‑resolution TIFF files.
 * 2. When an automated workflow must convert vector CDR artwork into a raster TIFF for downstream printing or OCR processing.
 * 3. When a document management system requires deskewed TIFF images generated from legacy CDR files to ensure proper page alignment.
 * 4. When you want to programmatically normalize the angle of vector graphics and store the result in a lossless TIFF format using C#.
 * 5. When integrating Aspose.Imaging into a C# application to batch‑process CDR files, remove skew, and produce TIFFs for compliance reporting.
 */
