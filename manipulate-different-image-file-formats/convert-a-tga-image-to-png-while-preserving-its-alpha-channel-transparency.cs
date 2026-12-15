// HOW-TO: Convert TGA Image to PNG with Alpha Transparency in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.tga";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var options = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    CompressionLevel = 9,
                    FilterType = PngFilterType.Avg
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
 * 1. When you need to import legacy TGA textures into a modern game engine that only accepts PNG files with transparent backgrounds.
 * 2. When you are preparing assets for a web application and must preserve the original alpha channel while reducing file size.
 * 3. When converting batch graphics from a digital art pipeline that outputs TGA to PNG for cross‑platform mobile apps.
 * 4. When you receive scanned images in TGA format from a graphics vendor and need to store them as lossless PNGs with full transparency for archival.
 * 5. When automating a build process that transforms TGA sprites into PNGs for use in UI overlays while applying maximum compression.
 */
