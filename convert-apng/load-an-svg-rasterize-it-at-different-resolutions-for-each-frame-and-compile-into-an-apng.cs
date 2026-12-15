// HOW-TO: Create Animated PNG From SVG At Multiple Resolutions In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (Image svgImage = Image.Load(inputPath))
            {
                int[] sizes = { 200, 400, 600 };
                int canvasWidth = sizes[0];
                int canvasHeight = sizes[0];

                var apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 100,
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (ApngImage apng = (ApngImage)Image.Create(apngOptions, canvasWidth, canvasHeight))
                {
                    foreach (int size in sizes)
                    {
                        var rasterOptions = new SvgRasterizationOptions
                        {
                            PageWidth = size,
                            PageHeight = size
                        };
                        var pngOptions = new PngOptions
                        {
                            VectorRasterizationOptions = rasterOptions
                        };

                        using (MemoryStream ms = new MemoryStream())
                        {
                            svgImage.Save(ms, pngOptions);
                            ms.Position = 0;
                            using (RasterImage raster = (RasterImage)Image.Load(ms))
                            {
                                apng.AddFrame(raster);
                            }
                        }
                    }

                    apng.Save();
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
 * 1. When you need to generate a responsive animated icon that scales smoothly on different screen densities by converting a single SVG into an APNG with frames at 1x, 2x, and 3x sizes.
 * 2. When you want to create a lightweight animated illustration for web or mobile apps without storing separate PNG files for each resolution, using Aspose.Imaging to rasterize the SVG on the fly.
 * 3. When an e‑learning platform requires a high‑quality animated diagram that adapts to various display resolutions, and you need to produce it programmatically in C#.
 * 4. When a game developer wants to embed an animated sprite derived from vector artwork, automatically generating the required frame sizes for retina and standard displays.
 * 5. When a reporting tool must embed a vector‑based animated logo into PDF or HTML output, and you need to convert the SVG into a multi‑frame APNG with consistent timing using C#.
 */
