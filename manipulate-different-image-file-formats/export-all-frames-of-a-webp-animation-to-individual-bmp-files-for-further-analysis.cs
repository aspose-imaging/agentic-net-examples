// HOW-TO: Export Each Frame Of A WebP Animation To BMP Files In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.webp";
            string outputDir = "output_frames";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                if (image is WebPImage webp)
                {
                    int frameCount = webp.Pages.Length;
                    for (int i = 0; i < frameCount; i++)
                    {
                        string outputPath = Path.Combine(outputDir, $"frame_{i + 1}.bmp");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        BmpOptions options = new BmpOptions();
                        options.MultiPageOptions = new MultiPageOptions(new IntRange(i, 1));

                        var page = (RasterImage)webp.Pages[i];
                        page.Save(outputPath, options);
                    }
                }
                else
                {
                    Console.Error.WriteLine("The input file is not a WebP image.");
                    return;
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
 * 1. When you need to analyze individual frames of an animated WebP for quality testing, you can extract them as BMP files using C#.
 * 2. When creating a frame‑by‑frame visual comparison between a WebP animation and other formats, exporting each frame to BMP simplifies pixel‑level inspection.
 * 3. When a legacy system only accepts BMP images, converting each WebP animation frame to BMP enables compatibility without losing frame order.
 * 4. When performing automated image processing or computer‑vision tasks on each animation frame, saving them as separate BMP files allows easy loading into libraries that require raster images.
 * 5. When generating documentation or thumbnails for each step of an animated WebP, extracting frames to BMP provides high‑resolution, lossless source files for further editing.
 */
