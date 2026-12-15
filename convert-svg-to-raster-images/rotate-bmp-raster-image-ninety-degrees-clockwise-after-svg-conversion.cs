// HOW-TO: Rotate BMP Image 90 Degrees Clockwise After SVG Conversion in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputSvgPath = "input.svg";
            string outputBmpPath = "rotated.bmp";

            // Verify input file exists
            if (!File.Exists(inputSvgPath))
            {
                Console.Error.WriteLine($"File not found: {inputSvgPath}");
                return;
            }

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputBmpPath) ?? ".";
            Directory.CreateDirectory(outputDir);

            // Convert SVG to BMP
            using (Image svgImage = Image.Load(inputSvgPath))
            {
                var rasterizationOptions = new SvgRasterizationOptions
                {
                    PageWidth = svgImage.Width,
                    PageHeight = svgImage.Height
                };

                var bmpOptions = new BmpOptions
                {
                    VectorRasterizationOptions = rasterizationOptions
                };

                svgImage.Save(outputBmpPath, bmpOptions);
            }

            // Rotate the BMP 90 degrees clockwise
            using (RasterImage bmpImage = (RasterImage)Image.Load(outputBmpPath))
            {
                bmpImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
                bmpImage.Save(outputBmpPath);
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
 * 1. When you need to generate a bitmap thumbnail from an SVG and orient it correctly for display in a Windows desktop application.
 * 2. When a reporting tool requires BMP images with a specific rotation, and the source graphics are provided as scalable SVG files.
 * 3. When converting vector logos to BMP format for legacy hardware that only supports raster images, and the logo must be rotated to match the device’s layout.
 * 4. When preparing assets for a game that uses BMP sprites, starting from SVG artwork and needing a 90‑degree clockwise orientation.
 * 5. When automating a batch process that transforms SVG icons into rotated BMP files for inclusion in PDF documents or printed materials.
 */
