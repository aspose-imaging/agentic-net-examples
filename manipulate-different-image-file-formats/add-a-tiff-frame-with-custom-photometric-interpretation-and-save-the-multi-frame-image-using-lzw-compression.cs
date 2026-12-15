// HOW-TO: Add Custom Photometric TIFF Frame and Save with LZW Compression in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output\\result.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.FileFormats.Tiff.TiffImage tiff = (Aspose.Imaging.FileFormats.Tiff.TiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int width = tiff.Width;
                int height = tiff.Height;

                TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                options.Compression = TiffCompressions.Lzw;
                options.Photometric = TiffPhotometrics.Rgb;

                Aspose.Imaging.FileFormats.Tiff.TiffFrame newFrame = new Aspose.Imaging.FileFormats.Tiff.TiffFrame(options, width, height);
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
 * 1. When you need to combine multiple images into a single multi‑page TIFF for archival while preserving color accuracy using a specific photometric interpretation.
 * 2. When generating a TIFF document that must be compatible with printers or scanners that require LZW compression to reduce file size without losing quality.
 * 3. When creating a medical imaging report where each slice is added as a separate frame with RGB photometric settings for consistent display across viewers.
 * 4. When developing a batch process that appends new pages to an existing TIFF and saves the result using lossless LZW compression to meet regulatory storage standards.
 * 5. When building a GIS application that stores layered raster data in a multi‑frame TIFF, needing custom photometric settings for correct color rendering.
 */
