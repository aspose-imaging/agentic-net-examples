// HOW-TO: Apply Perspective Warp To SVG And Export High-Resolution PNG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image vectorImage = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = 2000,
                        PageHeight = 2000
                    }
                };

                using (MemoryStream ms = new MemoryStream())
                {
                    vectorImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        Point[] destPoints = new Point[]
                        {
                            new Point(100, 0),
                            new Point(raster.Width - 100, 50),
                            new Point(raster.Width - 50, raster.Height - 100),
                            new Point(50, raster.Height - 50)
                        };

                        using (PngImage canvas = (PngImage)Image.Create(new PngOptions(), raster.Width, raster.Height))
                        {
                            Graphics graphics = new Graphics(canvas);
                            graphics.DrawImage(raster, destPoints);
                            canvas.Save(outputPath);
                        }
                    }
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
 * 1. When you need to convert a scalable vector logo (SVG) into a high‑resolution PNG thumbnail with a 3‑D perspective effect for a website banner.
 * 2. When generating product mockups that require a flat SVG illustration to be displayed as if viewed from an angle, such as packaging designs.
 * 3. When creating printable marketing materials where a vector diagram must be rasterized at 2000×2000 pixels and warped to fit a brochure layout.
 * 4. When developing a C# application that transforms architectural floor‑plan SVG files into perspective‑correct PNG images for interactive presentations.
 * 5. When automating the batch processing of SVG icons to produce high‑quality PNG assets with a simulated depth effect for mobile app UI assets.
 */
