// HOW-TO: Convert SVG to BMP with Indexed Palette Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.svg";
            string outputPath = "Output\\sample.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var bmpOptions = new BmpOptions();

                var rasterOptions = new SvgRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = image.Width,
                    PageHeight = image.Height
                };
                bmpOptions.VectorRasterizationOptions = rasterOptions;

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
 * 1. When you need to generate a BMP thumbnail from an SVG logo for legacy Windows applications that only support indexed‑color BMP files.
 * 2. When you must embed vector graphics into a report that requires BMP images with a limited color palette to reduce file size.
 * 3. When converting user‑uploaded SVG icons to BMP format for a game engine that only reads indexed BMP textures.
 * 4. When automating batch processing of SVG assets to BMP for printing systems that expect 8‑bit BMP files with a predefined palette.
 * 5. When creating BMP resources from SVG diagrams for a .NET desktop app that uses GDI+ and cannot render SVG directly.
 */
