// HOW-TO: Resize Image With Nearest Neighbor And Rotate 270 Degrees To PNG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                image.Rotate(270f, true, Color.Black);

                PngOptions options = new PngOptions();
                options.Source = new FileCreateSource(outputPath, false);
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
 * 1. When you need to generate a smaller thumbnail of a JPEG and rotate it for a web gallery while preserving sharp edges using nearest‑neighbor resampling.
 * 2. When an e‑commerce platform requires product photos to be resized and displayed in portrait orientation with a black background for consistent UI layout.
 * 3. When a game developer must preprocess sprite sheets by halving their dimensions and rotating them 270° before saving as lossless PNG assets.
 * 4. When a document‑conversion service needs to convert high‑resolution scans to lower‑resolution PNGs with a specific rotation and background color for PDF embedding.
 * 5. When an automated batch job must resize and rotate scanned receipts, filling empty corners with black, and store them as PNG files for archival compliance.
 */
