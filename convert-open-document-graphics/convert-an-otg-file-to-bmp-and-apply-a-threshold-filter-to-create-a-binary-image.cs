// HOW-TO: Convert OTG to BMP and Apply Fixed Threshold Binarization in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = "input.otg";
            string outputPath = "output\\result.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    raster.BinarizeFixed(128);
                }

                image.Save(outputPath, new BmpOptions());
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
 * 1. When you need to transform a proprietary OTG file into a BMP raster for compatibility with legacy Windows applications.
 * 2. When you want to generate a black‑and‑white binary image for OCR preprocessing by applying a fixed threshold.
 * 3. When you must batch‑process scanned OTG documents and store the results as BMP files for printing.
 * 4. When you are building a C# utility that extracts image data from OTG files and prepares it for pixel‑level analysis or computer‑vision algorithms.
 * 5. When you need to automatically create the output folder while converting and binarizing images in an automated workflow.
 */
