// HOW-TO: Convert BMP to SVG with Inverted Colors Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/input.bmp";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                int width = raster.Width;
                int height = raster.Height;

                var rect = new Rectangle(0, 0, width, height);
                int[] pixels = raster.LoadArgb32Pixels(rect);

                for (int i = 0; i < pixels.Length; i++)
                {
                    Aspose.Imaging.Color color = Aspose.Imaging.Color.FromArgb(pixels[i]);
                    byte a = color.A;
                    byte r = (byte)(255 - color.R);
                    byte g = (byte)(255 - color.G);
                    byte b = (byte)(255 - color.B);
                    pixels[i] = Aspose.Imaging.Color.FromArgb(a, r, g, b).ToArgb();
                }

                raster.SaveArgb32Pixels(rect, pixels);

                var svgOptions = new SvgOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = width,
                        PageHeight = height
                    }
                };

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
 * 1. When you need to generate scalable vector graphics from legacy BMP assets while applying a color‑inversion filter for a dark‑theme preview.
 * 2. When an application must programmatically transform bitmap icons into SVG files with custom color mapping for responsive web design.
 * 3. When you want to batch‑process scanned BMP documents, invert their colors, and export them as SVG for lossless scaling in print workflows.
 * 4. When a game engine requires converting BMP textures to SVG with inverted palettes to create stylized vector sprites at runtime.
 * 5. When a reporting tool needs to embed BMP charts as SVG graphics with a negative‑color effect for high‑contrast PDF generation.
 */
