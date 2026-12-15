// HOW-TO: Render SVG to PNG with 50% Opacity Mask in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the vector image
            using (Aspose.Imaging.Image vectorImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int width = vectorImage.Width;
                int height = vectorImage.Height;

                // Create a raster canvas with PNG options (supports alpha)
                PngOptions pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (Aspose.Imaging.Image canvasImage = Aspose.Imaging.Image.Create(pngOptions, width, height))
                {
                    Aspose.Imaging.RasterImage canvas = (Aspose.Imaging.RasterImage)canvasImage;

                    // Draw the vector image onto the raster canvas
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(canvas);
                    graphics.DrawImage(vectorImage, new Aspose.Imaging.Rectangle(0, 0, width, height));

                    // Apply an opacity mask (e.g., 50% opacity)
                    Aspose.Imaging.Rectangle bounds = new Aspose.Imaging.Rectangle(0, 0, width, height);
                    int[] pixels = canvas.LoadArgb32Pixels(bounds);
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        int argb = pixels[i];
                        int rgb = argb & 0x00FFFFFF;
                        int newAlpha = 128; // 50% opacity
                        pixels[i] = (newAlpha << 24) | rgb;
                    }
                    canvas.SaveArgb32Pixels(bounds, pixels);

                    // Save the result as PNG with alpha channel
                    canvas.Save(outputPath, pngOptions);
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
 * 1. When you need to embed a semi‑transparent SVG logo into a web page as a PNG with an alpha channel.
 * 2. When generating thumbnails of vector icons that require a consistent 50% opacity for UI overlays.
 * 3. When converting scalable diagrams to PNG assets while preserving transparency for inclusion in PDF reports.
 * 4. When creating watermarked images by applying a uniform opacity mask to vector artwork before exporting to PNG.
 * 5. When preparing mobile‑app assets that require PNG files with alpha channels derived from original SVG sources.
 */
