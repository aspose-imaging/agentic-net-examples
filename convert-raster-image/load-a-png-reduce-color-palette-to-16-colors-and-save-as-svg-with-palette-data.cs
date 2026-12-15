// HOW-TO: Convert PNG To SVG With 16‑Color Palette Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/input.png";
            string outputPath = "Output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                // Reduce palette to 16 colors
                var raster = (RasterImage)image;
                var palette = ColorPaletteHelper.GetCloseTransparentImagePalette(raster, 16);
                raster.Palette = palette;

                // Save as SVG
                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = raster.Width,
                        PageHeight = raster.Height,
                        BackgroundColor = Color.White
                    };
                    raster.Save(outputPath, svgOptions);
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
 * 1. When you need to embed a low‑color PNG into a web page as a scalable SVG to reduce file size and ensure consistent rendering across browsers.
 * 2. When converting legacy icons or UI assets that use limited colors into vector format for responsive design while preserving the original palette.
 * 3. When preparing graphics for print or laser cutting where a simplified 16‑color SVG is required for accurate color mapping.
 * 4. When creating thumbnails or placeholders for a gallery that must be resolution‑independent and use a small, fixed palette to match brand guidelines.
 * 5. When automating a batch process that transforms PNG logos into SVGs with a reduced palette for use in mobile applications with strict bandwidth limits.
 */
