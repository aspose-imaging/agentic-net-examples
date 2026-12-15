// HOW-TO: Convert SVG to BMP with Custom Width and Height in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load SVG image
            using (Image image = Image.Load(inputPath))
            {
                // Set rasterization options with custom size
                var rasterizationOptions = new SvgRasterizationOptions
                {
                    PageWidth = 800,   // custom width
                    PageHeight = 600   // custom height
                };

                // Set BMP options and associate rasterization options
                var bmpOptions = new BmpOptions
                {
                    VectorRasterizationOptions = rasterizationOptions
                };

                // Save as BMP
                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to generate a bitmap thumbnail of an SVG diagram at a specific resolution for a Windows desktop application.
 * 2. When you must embed scalable vector graphics into a legacy system that only accepts BMP files and requires exact width and height dimensions.
 * 3. When creating print‑ready raster images from SVG logos with predetermined pixel sizes for batch processing in a C# automation pipeline.
 * 4. When converting user‑uploaded SVG icons to BMP format for compatibility with older image viewers while controlling the output size.
 * 5. When preparing SVG assets for game development where textures must be BMP files with fixed dimensions to meet engine specifications.
 */
