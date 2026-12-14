// HOW-TO: Convert PNG to SVG with Original Dimensions in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\image.png";
        string outputPath = "Output\\image.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                var raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Input image is not a raster image.");
                    return;
                }

                int width = raster.Width;
                int height = raster.Height;

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = width,
                        PageHeight = height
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
 * 1. When you need to embed a raster PNG into a web page as scalable SVG while keeping its original width and height.
 * 2. When you want to generate SVG assets from user‑uploaded PNG logos for responsive design using Aspose.Imaging in a C# backend.
 * 3. When an automated build process must convert product screenshots (PNG) to vector‑friendly SVG files for documentation without losing layout.
 * 4. When a desktop application has to batch‑process PNG icons and output SVG files with a white background for consistent theming.
 * 5. When a reporting service requires converting PNG charts to SVG to enable lossless scaling in PDF exports using C#.
 */
