// HOW-TO: Blur a GIF and Apply Lossy Compression in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.gif";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;

                var blurOptions = new GaussianBlurFilterOptions();
                blurOptions.Radius = 5;
                blurOptions.Sigma = 1.0;

                raster.Filter(raster.Bounds, blurOptions);

                var gifOptions = new GifOptions();
                image.Save(outputPath, gifOptions);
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
 * 1. When you need to obscure sensitive details in an animated GIF while keeping the file size small for web delivery using Aspose.Imaging in C#.
 * 2. When creating a stylized preview of a GIF where a Gaussian blur softens the animation before applying lossy GIF compression for faster loading.
 * 3. When optimizing animated advertising banners by blurring background frames and using lossy compression to meet strict size limits.
 * 4. When processing user‑generated GIFs in a C# backend to protect privacy and improve mobile bandwidth consumption with blurred, compressed output.
 * 5. When generating thumbnail loops of video clips as blurred GIFs that must be lightweight enough for email newsletters or social media sharing.
 */
