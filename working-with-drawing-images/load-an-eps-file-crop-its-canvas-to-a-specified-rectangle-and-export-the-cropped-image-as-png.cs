// HOW-TO: Crop EPS Canvas to Rectangle and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
            string inputPath = "input.eps";
            string outputPath = "output\\cropped.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                var cropRect = new Rectangle(50, 50, 200, 200);
                epsImage.Crop(cropRect);
                var pngOptions = new PngOptions();
                epsImage.Save(outputPath, pngOptions);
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
 * 1. When you need to extract a specific portion of a vector EPS logo for use on a website and deliver it as a PNG thumbnail.
 * 2. When preparing print‑ready artwork where only a defined area of an EPS illustration should be exported to a raster format for preview.
 * 3. When automating batch processing to trim whitespace around EPS diagrams before embedding them in a PDF report as PNG images.
 * 4. When converting EPS floor plans to PNG snapshots focused on a particular room section for a real‑estate mobile app.
 * 5. When generating cropped PNG assets from EPS icons to match UI layout constraints in a C# desktop application.
 */
