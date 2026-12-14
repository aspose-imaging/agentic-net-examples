// HOW-TO: Crop a PNG Image to a Centered Square in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
            string inputPath = "Input/source.png";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputPath = "Output/cropped.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int side = Math.Min(image.Width, image.Height);
                int x = (image.Width - side) / 2;
                int y = (image.Height - side) / 2;

                var rect = new Rectangle(x, y, side, side);
                image.Crop(rect);

                var options = new PngOptions();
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
 * 1. When you need to generate square thumbnails from user‑uploaded PNG photos for a web gallery.
 * 2. When preparing profile pictures that must be a centered square before storing them in a database.
 * 3. When converting rectangular PNG assets into uniformly sized icons for a mobile app UI.
 * 4. When processing scanned PNG documents to extract a centered square region for OCR preprocessing.
 * 5. When standardizing product images to a square format for e‑commerce listings using Aspose.Imaging in C#.
 */
