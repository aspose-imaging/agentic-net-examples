// HOW-TO: Add a New LZW Compressed Frame to an Existing TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output\\result.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                int width = tiff.Width;
                int height = tiff.Height;

                TiffOptions frameOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                TiffFrame newFrame = new TiffFrame(frameOptions, width, height);

                tiff.AddFrame(newFrame);
                tiff.Save(outputPath);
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
 * 1. When you need to append a blank or generated image as an additional page to a multi‑page TIFF while preserving LZW compression for reduced file size.
 * 2. When a document management system must programmatically add a new scanned page to an existing TIFF archive without re‑encoding the whole file.
 * 3. When creating a multi‑page medical image file (e.g., DICOM‑derived TIFF) and you need to insert a new frame with lossless compression using Aspose.Imaging for .NET.
 * 4. When building a batch image processing pipeline that adds a watermark or overlay as a separate frame to existing TIFF files while keeping them compatible with legacy viewers.
 * 5. When generating a TIFF report that combines charts and tables, and you need to add each chart as a new LZW‑compressed frame to the final document.
 */
