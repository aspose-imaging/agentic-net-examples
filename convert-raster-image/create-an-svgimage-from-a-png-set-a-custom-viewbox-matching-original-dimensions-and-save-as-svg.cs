// HOW-TO: Convert PNG to SVG with Exact Viewbox Size in C# (Aspose.Imaging for .NET)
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
                int width = image.Width;
                int height = image.Height;

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = width,
                        PageHeight = height,
                        BackgroundColor = Color.White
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
 * 1. When you need to embed a raster PNG into a responsive web page as scalable SVG while keeping the original pixel dimensions.
 * 2. When generating vector graphics for print layouts from user‑uploaded PNG logos and you must preserve the exact width and height in the SVG viewbox.
 * 3. When automating a batch process that converts product images from PNG to SVG for a design system that requires a white background and precise sizing.
 * 4. When creating SVG placeholders for mobile apps that need to retain the original PNG resolution for accurate layout calculations.
 * 5. When integrating Aspose.Imaging in a C# service to transform PNG icons into SVG files with a matching viewbox for consistent rendering across browsers.
 */
