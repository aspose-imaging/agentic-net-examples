// HOW-TO: Invert BMP Colors and Save as SVG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "Input\\image.bmp";
            string outputPath = "Output\\inverted.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                var rect = new Rectangle(0, 0, raster.Width, raster.Height);
                int[] pixels = raster.LoadArgb32Pixels(rect);

                for (int i = 0; i < pixels.Length; i++)
                {
                    int pixel = pixels[i];
                    int a = (pixel >> 24) & 0xFF;
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;

                    r = 255 - r;
                    g = 255 - g;
                    b = 255 - b;

                    pixels[i] = (a << 24) | (r << 16) | (g << 8) | b;
                }

                raster.SaveArgb32Pixels(rect, pixels);

                using (SvgOptions options = new SvgOptions())
                {
                    raster.Save(outputPath, options);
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
 * 1. When you need to generate a negative‑style version of a legacy BMP logo for web graphics and output it as scalable SVG.
 * 2. When an application must programmatically invert colors of a bitmap before converting it to a vector format for responsive UI icons.
 * 3. When you want to preprocess scanned BMP documents by applying a color inversion filter and then store them as SVG for lossless scaling.
 * 4. When a batch job has to transform BMP assets into SVG with inverted colors to match a dark‑theme design palette.
 * 5. When you are building a C# service that receives BMP images, applies a photographic negative effect, and returns the result as an SVG file for downstream vector processing.
 */
