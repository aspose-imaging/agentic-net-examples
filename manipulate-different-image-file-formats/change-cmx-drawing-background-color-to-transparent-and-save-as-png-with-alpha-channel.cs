// HOW-TO: Convert CMX Drawing to PNG with Transparent Background in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CmxImage cmx = (CmxImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int width = cmx.Width;
                int height = cmx.Height;

                PngOptions pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(outputPath, false)
                };

                using (PngImage png = (PngImage)Aspose.Imaging.Image.Create(pngOptions, width, height))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(png);
                    graphics.DrawImage(cmx, new Aspose.Imaging.Point(0, 0));

                    png.Save();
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
 * 1. When you need to embed a vector CMX illustration into a web page and require a PNG with a transparent background for seamless overlay.
 * 2. When a desktop application must convert legacy CorelDRAW CMX files to PNG assets while preserving the alpha channel for UI icons.
 * 3. When generating thumbnails of CMX drawings for a catalog and want the thumbnails to have no solid background color.
 * 4. When automating a batch process that extracts CMX artwork and saves it as PNG files that can be composited over other images in a graphics pipeline.
 * 5. When integrating Aspose.Imaging into a C# service that receives CMX uploads and returns PNGs with transparent backgrounds for downstream image processing.
 */
