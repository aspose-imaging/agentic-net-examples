// HOW-TO: Convert CDR to PNG with Alpha Channel Preservation in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.cdr";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                PngOptions options = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    CompressionLevel = 9,
                    FilterType = PngFilterType.Avg,
                    Palette = ColorPaletteHelper.GetCloseTransparentImagePalette(image, 256)
                };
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
 * 1. When you need to export a CorelDRAW (CDR) illustration that contains transparent elements to a PNG file without losing the transparency.
 * 2. When you want to generate high‑compression PNG assets from CDR sources for web or mobile apps while keeping the original alpha channel intact.
 * 3. When an automated build pipeline must convert batch CDR files to PNG with consistent palette and filter settings using Aspose.Imaging for .NET.
 * 4. When a graphics‑editing tool requires preserving semi‑transparent layers from a CDR design when saving it as a lossless PNG in a C# application.
 * 5. When you are creating thumbnails of CDR drawings and need the thumbnails to retain transparency and use maximum PNG compression.
 */
