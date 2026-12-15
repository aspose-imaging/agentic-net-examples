// HOW-TO: Apply Ordered Dithering to PSD and Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = @"C:\Images\input.psd";
            string outputPath = @"C:\Images\output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                // Ensure the image is a raster image to apply dithering
                if (image is RasterImage rasterImage)
                {
                    // Apply ordered (threshold) dithering with 8-bit palette (256 colors)
                    rasterImage.Dither(DitheringMethod.ThresholdDithering, 8);
                }
                else
                {
                    Console.Error.WriteLine("Loaded image is not a raster image and cannot be dithered.");
                    return;
                }

                PdfOptions pdfOptions = new PdfOptions();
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
 * 1. When you need to reduce the color depth of a Photoshop PSD file for printing or web preview while preserving visual detail, you can apply ordered dithering and export it as a PDF using C#.
 * 2. When a workflow requires converting layered PSD assets into a single‑page PDF for client review, and you want to ensure the output uses a limited 256‑color palette with dithering to avoid banding.
 * 3. When automating batch processing of design files, you can programmatically load each PSD, apply threshold dithering to create a consistent look across documents, and save them as PDFs for archival.
 * 4. When integrating Aspose.Imaging into a .NET application that generates reports, you may need to embed dithered PSD graphics into PDF pages to keep file size low while maintaining image quality.
 * 5. When a developer must validate that a loaded image is raster before applying image effects, the code demonstrates checking the type, dithering the PSD, and saving the result as a PDF in C#.
 */
