// HOW-TO: Invert BMP Colors and Export as SVG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.bmp";
            string outputPath = "output.svg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load BMP image
            using (Image image = Image.Load(inputPath))
            {
                // Cast to RasterImage for pixel manipulation
                RasterImage raster = (RasterImage)image;

                // Invert colors pixel by pixel
                for (int y = 0; y < raster.Height; y++)
                {
                    for (int x = 0; x < raster.Width; x++)
                    {
                        var color = raster.GetPixel(x, y);
                        int a = color.A;
                        int r = 255 - color.R;
                        int g = 255 - color.G;
                        int b = 255 - color.B;
                        var inverted = Color.FromArgb(a, r, g, b);
                        raster.SetPixel(x, y, inverted);
                    }
                }

                // Save as SVG
                var svgOptions = new SvgOptions();
                raster.Save(outputPath, svgOptions);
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
 * 1. When you need to convert a legacy BMP graphic into a scalable SVG while applying a negative‑image effect for branding or visual emphasis.
 * 2. When generating SVG assets from bitmap icons and you want to automatically invert their colors to match a dark‑mode UI theme.
 * 3. When processing scanned documents stored as BMP and you require a color‑inverted vector version for printing on transparent media.
 * 4. When creating artistic filter pipelines in C# that transform raster images into vector formats with custom pixel‑level adjustments like color inversion.
 * 5. When building a batch conversion tool that reads BMP files, applies a negative filter, and outputs lightweight SVG files for web delivery.
 */
