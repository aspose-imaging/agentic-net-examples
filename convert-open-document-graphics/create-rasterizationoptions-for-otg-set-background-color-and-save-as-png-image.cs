// HOW-TO: Convert OTG Vector File to PNG with White Background in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = Path.Combine("Input", "sample.otg");
            string outputPath = Path.Combine("Output", "sample.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var rasterOptions = new OtgRasterizationOptions();
                rasterOptions.BackgroundColor = Color.White;

                using (PngOptions pngOptions = new PngOptions())
                {
                    pngOptions.VectorRasterizationOptions = rasterOptions;
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to display an OTG vector diagram on a web page that only supports PNG images, you can rasterize it with a white background using Aspose.Imaging in C#.
 * 2. When generating printable reports that require vector graphics from OTG files to be embedded as high‑quality PNG thumbnails, this code converts and sets a consistent background color.
 * 3. When automating a batch process that converts legacy OTG assets to PNG for use in mobile apps, the rasterization options ensure the images have a solid background.
 * 4. When integrating a document workflow that receives OTG files and must store them as PNG files in a database, this snippet provides a reliable C# solution with background control.
 * 5. When creating a server‑side service that transforms user‑uploaded OTG illustrations into PNGs for preview generation, the code handles loading, rasterizing, and saving with a white canvas.
 */
