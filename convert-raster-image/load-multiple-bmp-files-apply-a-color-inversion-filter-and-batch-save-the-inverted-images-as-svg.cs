// HOW-TO: Batch Invert BMP Colors and Save as SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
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
            string inputFolder = "input";
            string outputFolder = "output";

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            string[] inputFiles = Directory.GetFiles(inputFolder, "*.bmp");
            foreach (string inputPath in inputFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".svg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = (RasterImage)image;
                    for (int y = 0; y < raster.Height; y++)
                    {
                        for (int x = 0; x < raster.Width; x++)
                        {
                            Aspose.Imaging.Color color = raster.GetPixel(x, y);
                            Aspose.Imaging.Color inverted = Aspose.Imaging.Color.FromArgb(
                                color.A,
                                (byte)(255 - color.R),
                                (byte)(255 - color.G),
                                (byte)(255 - color.B));
                            raster.SetPixel(x, y, inverted);
                        }
                    }

                    SvgOptions svgOptions = new SvgOptions();
                    SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions
                    {
                        PageWidth = raster.Width,
                        PageHeight = raster.Height,
                        BackgroundColor = Aspose.Imaging.Color.White
                    };
                    svgOptions.VectorRasterizationOptions = rasterOptions;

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
 * 1. When you need to automatically convert a folder of legacy BMP icons into inverted‑color SVG graphics for a modern web UI.
 * 2. When a desktop application must preprocess scanned BMP documents by applying a negative filter before exporting them as scalable SVG files.
 * 3. When a game developer wants to generate night‑mode versions of BMP textures by inverting colors and saving them in SVG for resolution‑independent rendering.
 * 4. When an automated build pipeline has to batch‑process BMP assets, apply a color‑negative effect, and store the results as SVG for vector‑based reporting.
 * 5. When a data‑visualization tool requires BMP chart images to be color‑inverted and converted to SVG to maintain quality at any display size.
 */
