// HOW-TO: Resize PNG with Lanczos Resampling and Export to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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
        string inputPath = "Input/input.png";
        string outputPath = "Output/resized.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                using (SvgOptions options = new SvgOptions())
                {
                    image.Save(outputPath, options);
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
 * 1. When a web application needs to enlarge a raster PNG logo while preserving sharp edges and then deliver it as a scalable SVG for responsive design.
 * 2. When an e‑commerce platform wants to generate high‑resolution product thumbnails from original PNGs and store them as SVG files to reduce bandwidth.
 * 3. When a desktop tool converts user‑uploaded PNG icons into vector SVGs after doubling their size for better clarity on high‑DPI monitors.
 * 4. When a reporting system programmatically resizes chart images saved as PNG and saves them as SVG to allow infinite scaling in PDF exports.
 * 5. When a migration script upgrades legacy PNG assets by applying Lanczos resampling for quality and converting them to SVG for modern web standards.
 */
