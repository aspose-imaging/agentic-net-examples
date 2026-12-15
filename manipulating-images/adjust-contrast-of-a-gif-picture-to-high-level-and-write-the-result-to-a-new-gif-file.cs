// HOW-TO: Increase GIF Contrast to High Level and Save as New GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input/input.gif";
            string outputPath = "output/output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    raster.AdjustContrast(100);
                    GifOptions options = new GifOptions();
                    raster.Save(outputPath, options);
                }
                else
                {
                    Console.Error.WriteLine("Unsupported image format.");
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
 * 1. When you need to enhance the visual impact of an animated GIF for a website banner by boosting its contrast before publishing.
 * 2. When processing user‑uploaded GIFs in a C# web service and you must standardize them with a high‑contrast look for better readability on mobile devices.
 * 3. When creating marketing email campaigns that require GIFs with vivid colors, you can programmatically increase contrast and save the result as a new file.
 * 4. When building a desktop application that batch‑processes GIF assets, this code lets you adjust each image’s contrast to a high level without manual editing.
 * 5. When integrating Aspose.Imaging into a C# workflow to prepare GIFs for print or presentation slides, you can raise the contrast and export the modified GIF instantly.
 */
