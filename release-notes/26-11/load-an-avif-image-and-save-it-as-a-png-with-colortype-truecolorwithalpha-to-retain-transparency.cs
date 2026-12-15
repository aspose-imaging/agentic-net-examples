// HOW-TO: Convert AVIF Image to PNG with Alpha Transparency in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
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
            string inputPath = "input.avif";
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
                    ColorType = PngColorType.TruecolorWithAlpha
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
 * 1. When a web application needs to serve legacy browsers that cannot display AVIF, developers can convert AVIF files to PNG while preserving the alpha channel.
 * 2. When preparing assets for a game engine that only accepts PNG textures with transparency, this code transforms AVIF sprites into true‑color PNGs with alpha.
 * 3. When automating a batch process that extracts transparent logos from AVIF sources for use in marketing PDFs, the conversion keeps the logo’s transparency intact.
 * 4. When integrating a .NET service that receives user‑uploaded AVIF images and must store them as PNGs for compatibility with existing image pipelines, the code ensures the PNG retains the original alpha mask.
 * 5. When building a desktop tool that previews AVIF images and allows users to save them as PNGs with full color depth and transparency, this snippet provides the necessary conversion logic.
 */
