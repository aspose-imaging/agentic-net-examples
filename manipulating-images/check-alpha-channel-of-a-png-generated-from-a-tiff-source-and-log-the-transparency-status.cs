// HOW-TO: Check PNG Transparency After Converting TIFF to PNG in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input/input.tif";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image tiffImage = Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };
                tiffImage.Save(outputPath, pngOptions);
            }

            using (RasterImage pngRaster = (RasterImage)Image.Load(outputPath))
            {
                int[] argbPixels = pngRaster.LoadArgb32Pixels(pngRaster.Bounds);
                bool hasTransparency = false;
                foreach (int pixel in argbPixels)
                {
                    int alpha = (pixel >> 24) & 0xFF;
                    if (alpha < 255)
                    {
                        hasTransparency = true;
                        break;
                    }
                }
                Console.WriteLine(hasTransparency ? "PNG has transparency." : "PNG is fully opaque.");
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
 * 1. When you need to verify that a PNG generated from a multi‑page TIFF retains any transparent areas for web publishing.
 * 2. When you want to log whether a converted image contains an alpha channel before sending it to a graphics pipeline that only accepts opaque PNGs.
 * 3. When you are building an automated batch that converts TIFF assets to PNG and must flag files that require a background fill due to partial transparency.
 * 4. When you need to ensure compliance with a printing workflow that rejects PNGs with any transparency, so you can programmatically detect and handle them.
 * 5. When you are creating a diagnostic tool that reports the transparency status of images after format conversion for quality‑assurance testing.
 */
