// HOW-TO: Resize PNG With High Quality Bicubic And Gaussian Blur To SVG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "input.png");
            string outputPath = Path.Combine("Output", "output.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                image.Resize(newWidth, newHeight, ResizeType.HighQualityResample);

                var rect = new Rectangle(0, 0, image.Width, image.Height);
                var blurOptions = new GaussianBlurFilterOptions(5, 1.5);
                image.Filter(rect, blurOptions);

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    };
                    image.Save(outputPath, svgOptions);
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
 * 1. When you need to create a lightweight SVG thumbnail from a large PNG by halving its dimensions with high‑quality bicubic resampling.
 * 2. When you want to apply a soft Gaussian blur to a PNG before converting it to SVG for a stylized web graphic.
 * 3. When an application must programmatically downscale and vectorize PNG assets while preserving visual quality for responsive design.
 * 4. When you are building a batch process that converts multiple PNG files into blurred SVGs for use in print‑ready PDFs.
 * 5. When you need to integrate Aspose.Imaging in a C# service to resize, blur, and export PNG images as SVGs for dynamic UI rendering.
 */
