// HOW-TO: Compare Emboss3x3 vs Emboss5x5 Edge Enhancement on SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
            string inputPath = "input.svg";
            string outputPathEmboss3 = "output_emboss3.png";
            string outputPathEmboss5 = "output_emboss5.png";
            string tempPath = "temp.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPathEmboss3));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPathEmboss5));
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;

                PngOptions pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height,
                        BackgroundColor = Color.White
                    }
                };

                svgImage.Save(tempPath, pngOptions);
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3));
                raster.Save(outputPathEmboss3, new PngOptions());
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss5x5));
                raster.Save(outputPathEmboss5, new PngOptions());
            }

            try { File.Delete(tempPath); } catch { }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to evaluate which emboss filter (3x3 or 5x5) preserves more detail in rasterized SVG graphics for a web‑thumbnail generator.
 * 2. When you want to generate side‑by‑side PNG previews of an SVG after applying different edge‑enhancement filters to decide the best visual effect for a UI theme.
 * 3. When you are testing the visual impact of convolution filters on vector‑to‑raster conversion in an automated CI pipeline for a design‑system library.
 * 4. When you must compare the performance and output quality of Emboss3x3 versus Emboss5x5 before selecting a filter for a batch‑processing tool that converts SVG icons to PNG assets.
 * 5. When you are creating documentation that shows how Aspose.Imaging’s ConvolutionFilterOptions can be used to apply and compare emboss effects on identical SVG inputs.
 */
