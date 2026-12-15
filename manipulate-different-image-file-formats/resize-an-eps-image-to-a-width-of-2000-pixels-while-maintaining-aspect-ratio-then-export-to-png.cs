// HOW-TO: Resize EPS to 2000px Width and Convert to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = 2000;
                int newHeight = (int)Math.Round((double)image.Height * newWidth / image.Width);
                image.Resize(newWidth, newHeight);
                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to generate web‑ready thumbnails from high‑resolution EPS logos by scaling them to a fixed 2000‑pixel width while preserving proportions and saving as PNG.
 * 2. When a print‑to‑digital workflow requires converting vector EPS artwork to raster PNG files of a specific width for inclusion in PDF reports.
 * 3. When an e‑commerce platform must display product vector illustrations as PNG images with a consistent maximum width across all devices.
 * 4. When automating batch processing of EPS files to create uniformly sized PNG assets for mobile app UI without distortion.
 * 5. When integrating Aspose.Imaging in a C# service to dynamically resize uploaded EPS files to a 2000‑pixel width before storing them in a content‑delivery network.
 */
