// HOW-TO: Apply Perspective Distortion to SVG and Export High-Resolution PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image vectorImage = Image.Load(inputPath))
            {
                int width = 2000;
                int height = 1000;

                using (PngImage canvas = new PngImage(width, height, PngColorType.TruecolorWithAlpha))
                {
                    Graphics graphics = new Graphics(canvas);

                    PointF[] destPoints = new PointF[]
                    {
                        new PointF(0, 0),
                        new PointF(width, 0),
                        new PointF(width * 0.8f, height),
                        new PointF(width * 0.2f, height)
                    };

                    graphics.DrawImage(vectorImage, destPoints);

                    PngOptions options = new PngOptions();
                    canvas.Save(outputPath, options);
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
 * 1. When a developer needs to render a scalable vector logo onto a billboard‑style image for a marketing mock‑up, they can use this code to warp the SVG and save it as a high‑resolution PNG.
 * 2. When generating product packaging previews that require a realistic angled view of vector artwork, the code provides a quick way to apply a perspective transform and output a print‑ready PNG.
 * 3. When creating dynamic web banners that must display vector graphics at a specific tilt, developers can load the SVG, distort it to the desired perspective, and export a crisp PNG for the browser.
 * 4. When preparing large‑format signage files where the original SVG must be converted to a raster image with exact dimensions and perspective, this snippet automates the conversion using Aspose.Imaging.
 * 5. When building an automated pipeline that converts dozens of SVG icons into billboard‑style PNG thumbnails for a digital asset management system, the code handles the batch transformation and high‑resolution export.
 */
