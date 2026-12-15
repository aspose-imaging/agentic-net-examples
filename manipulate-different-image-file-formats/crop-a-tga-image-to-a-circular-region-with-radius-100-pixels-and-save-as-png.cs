// HOW-TO: Crop TGA Image to Circular Region and Save as PNG in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.tga";
        string outputPath = "output\\output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage source = (RasterImage)Image.Load(inputPath))
            {
                int width = source.Width;
                int height = source.Height;
                int[] srcPixels = source.LoadArgb32Pixels(new Rectangle(0, 0, width, height));
                int[] dstPixels = new int[srcPixels.Length];

                int cx = width / 2;
                int cy = height / 2;
                int radius = 100;
                int radiusSq = radius * radius;

                for (int y = 0; y < height; y++)
                {
                    int dy = y - cy;
                    int dySq = dy * dy;
                    for (int x = 0; x < width; x++)
                    {
                        int dx = x - cx;
                        if (dx * dx + dySq <= radiusSq)
                        {
                            dstPixels[y * width + x] = srcPixels[y * width + x];
                        }
                        else
                        {
                            dstPixels[y * width + x] = 0;
                        }
                    }
                }

                PngOptions pngOptions = new PngOptions();
                pngOptions.ColorType = PngColorType.TruecolorWithAlpha;

                using (RasterImage result = (RasterImage)Image.Create(pngOptions, width, height))
                {
                    result.SaveArgb32Pixels(new Rectangle(0, 0, width, height), dstPixels);
                    result.Save(outputPath);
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
 * 1. When you need to extract a circular logo from a TGA sprite sheet and export it as a PNG with transparency for use in a game UI.
 * 2. When generating profile picture thumbnails from high‑resolution TGA assets, cropping them to a fixed 100‑pixel radius circle before saving as PNG for web display.
 * 3. When converting legacy TGA textures into web‑friendly PNGs while applying a circular mask to remove unwanted corners in a C# image‑processing pipeline.
 * 4. When preparing circular icons from TGA source files for mobile apps, preserving the alpha channel by saving the result as a Truecolor PNG.
 * 5. When automating batch processing of TGA files to create circular cutouts for product catalogs, using C# to load, mask, and save each image as a PNG.
 */
