// HOW-TO: Apply Median Then Sharpen Filter to PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int medianSize = 3;
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(medianSize));
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());

                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to remove noise from a scanned PNG document before highlighting its edges for OCR preprocessing.
 * 2. When preparing product photos for an e‑commerce site, you can clean up grainy PNG images and sharpen details to improve visual appeal.
 * 3. When converting legacy raster graphics to a cleaner version for printing, applying a median filter followed by sharpening ensures smoother tones and crisp lines.
 * 4. When building a C# image‑analysis tool that requires denoised PNG inputs with enhanced edge contrast for feature detection.
 * 5. When automating batch processing of PNG screenshots, you can use Aspose.Imaging to median‑filter out compression artifacts and then sharpen edges for clearer presentation.
 */
