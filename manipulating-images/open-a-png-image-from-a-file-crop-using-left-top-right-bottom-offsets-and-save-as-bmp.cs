// HOW-TO: Crop PNG Image With Offsets And Save As BMP In C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            using (RasterImage rasterImage = (RasterImage)Image.Load(inputPath))
            {
                if (!rasterImage.IsCached)
                {
                    rasterImage.CacheData();
                }

                int left = 10;
                int right = 10;
                int top = 10;
                int bottom = 10;

                rasterImage.Crop(left, right, top, bottom);
                rasterImage.Save(outputPath, new BmpOptions());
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
 * 1. When you need to remove unwanted borders from a PNG screenshot and store the trimmed result as a BMP for legacy Windows applications.
 * 2. When a batch process must standardize image dimensions by cropping a fixed number of pixels on each side before converting PNG files to BMP for printing pipelines.
 * 3. When an automated tool extracts a region of interest from a PNG map tile and saves it as BMP to be used by a GIS system that only accepts BMP format.
 * 4. When a game asset pipeline requires cropping transparent padding from PNG textures and converting them to BMP for faster loading on older consoles.
 * 5. When a document generation service prepares PNG logos, crops them uniformly, and saves them as BMP to embed in PDFs that require BMP images.
 */
