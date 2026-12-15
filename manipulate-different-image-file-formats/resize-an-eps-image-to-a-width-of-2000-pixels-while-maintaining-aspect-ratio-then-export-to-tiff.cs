// HOW-TO: Resize EPS to 2000px Width and Convert to TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.eps";
        string outputPath = "Output\\resized.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                double scale = 2000.0 / epsImage.Width;
                int newHeight = (int)(epsImage.Height * scale);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = 2000,
                    PageHeight = newHeight
                };

                epsImage.Save(outputPath, tiffOptions);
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
 * 1. When a developer needs to generate high‑resolution TIFF previews of vector EPS artwork for printing or archival purposes.
 * 2. When an application must batch‑process EPS files, scaling them to a consistent width for a web‑based catalog while preserving aspect ratio.
 * 3. When converting EPS logos to TIFF format to embed them in PDF reports that require raster images.
 * 4. When preparing EPS graphics for OCR or image analysis pipelines that only accept TIFF input with a specific pixel width.
 * 5. When integrating Aspose.Imaging into a C# workflow to automatically resize and rasterize vector drawings for a digital asset management system.
 */
