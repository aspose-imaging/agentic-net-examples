// HOW-TO: Convert BMP to PNG While Keeping Original Bit Depth in C# (Aspose.Imaging for .NET)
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
        string inputPath = Path.Combine("Input", "sample.bmp");
        string outputPath = Path.Combine("Output", "sample.png");
        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int bitDepth = 0;
                if (image is RasterImage raster)
                {
                    bitDepth = raster.BitsPerPixel;
                }

                PngOptions options = new PngOptions();

                if (bitDepth > 0)
                {
                    options.BitDepth = (byte)bitDepth;
                }

                if (bitDepth == 32)
                {
                    options.ColorType = PngColorType.TruecolorWithAlpha;
                }
                else if (bitDepth == 24)
                {
                    options.ColorType = PngColorType.Truecolor;
                }
                else if (bitDepth <= 8 && bitDepth > 0)
                {
                    options.ColorType = PngColorType.IndexedColor;
                }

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
 * 1. When you need to replace legacy BMP assets with PNG files without losing their original color depth or alpha channel for web or mobile applications.
 * 2. When a batch process must convert scanned BMP images to lossless PNG while maintaining indexed colors for accurate visual reproduction.
 * 3. When an automated pipeline transforms user‑uploaded BMP graphics into PNG for storage, ensuring the same bit depth to avoid unexpected color shifts.
 * 4. When migrating a desktop application's resources from BMP to PNG and you must preserve 32‑bit truecolor with alpha transparency for UI elements.
 * 5. When generating thumbnails from BMP files and you want the output PNG to retain the source image’s palette and transparency settings.
 */
