// HOW-TO: Apply Gaussian Blur to SVG and Save as High Quality JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.jpg";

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
                int width = vectorImage.Width;
                int height = vectorImage.Height;

                using (RasterImage canvas = (RasterImage)Image.Create(
                    new JpegOptions
                    {
                        Quality = 100,
                        Source = new FileCreateSource(outputPath, false)
                    },
                    width,
                    height))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.DrawImage(vectorImage, new Rectangle(0, 0, width, height));

                    int radius = 5;
                    double sigma = 2.0;
                    canvas.Filter(
                        canvas.Bounds,
                        new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(radius, sigma));

                    canvas.Save();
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
 * 1. When you need to generate a blurred preview thumbnail of a vector logo for a web page.
 * 2. When you want to create a soft‑edge background image from an SVG for a marketing brochure.
 * 3. When you must convert high‑resolution vector artwork into a JPEG with maximum quality while applying a Gaussian blur for a UI effect.
 * 4. When you are building an automated pipeline that rasterizes SVG icons, adds a subtle blur, and stores them as JPEGs for email newsletters.
 * 5. When you need to preprocess vector illustrations with a Gaussian blur before feeding them into a machine‑learning model that expects JPEG inputs.
 */
