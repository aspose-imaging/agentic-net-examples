// HOW-TO: Apply Gaussian Blur and Edge Detection to SVG and Export as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(inputPath))
            {
                string tempPngPath = Path.Combine(Path.GetDirectoryName(outputPath), "temp.png");
                Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));

                PngOptions pngOptions = new PngOptions();
                pngOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                {
                    PageWidth = ((Aspose.Imaging.FileFormats.Svg.SvgImage)svgImage).Width,
                    PageHeight = ((Aspose.Imaging.FileFormats.Svg.SvgImage)svgImage).Height,
                    BackgroundColor = Aspose.Imaging.Color.White
                };
                svgImage.Save(tempPngPath, pngOptions);

                using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(tempPngPath))
                {
                    var gaussianOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                    raster.Filter(raster.Bounds, gaussianOptions);

                    double[,] edgeKernel = new double[,]
                    {
                        { -1, -1, -1 },
                        { -1, 8, -1 },
                        { -1, -1, -1 }
                    };
                    var convOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(edgeKernel);
                    raster.Filter(raster.Bounds, convOptions);

                    raster.Save(outputPath);
                }

                if (File.Exists(tempPngPath))
                {
                    File.Delete(tempPngPath);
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
 * 1. When you need to preprocess vector graphics by softening them and highlighting edges before converting them to raster PNGs for web thumbnails.
 * 2. When generating print‑ready PNGs from SVG logos with a blur effect to reduce aliasing and an edge‑detect filter for stylized outlines.
 * 3. When building a C# batch‑processing tool that automatically applies a Gaussian blur followed by custom convolution to a folder of SVG icons.
 * 4. When creating visual effects for a game UI where SVG assets must be blurred and edge‑enhanced before being saved as PNG textures.
 * 5. When implementing an automated pipeline that converts SVG diagrams to PNGs with preprocessing to improve OCR accuracy by smoothing and emphasizing edges.
 */
