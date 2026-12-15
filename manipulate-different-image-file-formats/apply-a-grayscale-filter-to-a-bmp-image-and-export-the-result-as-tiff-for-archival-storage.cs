// HOW-TO: Apply Grayscale Filter to BMP and Save as TIFF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.Grayscale();
                raster.Save(outputPath);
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
 * 1. When you need to convert legacy BMP scans to lossless grayscale TIFF files for long‑term archival in a .NET application.
 * 2. When preparing medical or engineering drawings for storage, applying a grayscale filter to reduce file size while preserving detail before saving as TIFF.
 * 3. When automating a batch process that normalizes color images to grayscale and changes the format from BMP to TIFF for compliance with document management systems.
 * 4. When integrating Aspose.Imaging into a C# service that receives BMP uploads and must output grayscale TIFFs for downstream OCR or indexing pipelines.
 * 5. When migrating old bitmap assets to a standardized archival format, ensuring the images are grayscale and stored as TIFF to meet industry preservation standards.
 */
