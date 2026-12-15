// HOW-TO: Create SVG from BMP with Dashed Border in C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string baseDir = Directory.GetCurrentDirectory();
                string inputPath = Path.Combine(baseDir, "Input", "sample.bmp");
                string outputPath = Path.Combine(baseDir, "Output", "result.svg");

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image bmpImage = Image.Load(inputPath))
                {
                    RasterImage raster = (RasterImage)bmpImage;
                    int width = raster.Width;
                    int height = raster.Height;

                    using (SvgOptions svgOptions = new SvgOptions())
                    {
                        using (Image svgImage = Image.Create(svgOptions, width, height))
                        {
                            Graphics graphics = new Graphics(svgImage);

                            Pen pen = new Pen(Aspose.Imaging.Color.Black);
                            pen.DashPattern = new float[] { 5, 2 };
                            graphics.DrawRectangle(pen, new Rectangle(0, 0, width, height));

                            graphics.DrawImage(raster, new Point(0, 0));

                            svgImage.Save(outputPath);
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to embed a bitmap into a scalable vector graphic for web pages while adding a custom dashed outline.
 * 2. When generating printable SVG assets from legacy BMP icons and you want consistent border styling across all files.
 * 3. When converting scanned BMP documents to SVG format and applying a visual separator to highlight the image edges.
 * 4. When creating automated reports that combine raster images with vector shapes, requiring a dashed rectangle around each image.
 * 5. When building a C# application that transforms BMP assets into SVG files with custom stroke dash arrays for use in responsive UI designs.
 */
