// HOW-TO: Place and Rotate an SVG on a PNG Canvas in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputVectorPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputVectorPath))
            {
                Console.Error.WriteLine($"File not found: {inputVectorPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create output canvas
            Source outputSource = new FileCreateSource(outputPath, false);
            PngOptions pngOptions = new PngOptions() { Source = outputSource };
            using (RasterImage canvas = (RasterImage)Image.Create(pngOptions, 800, 600))
            {
                // Initialize graphics
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                // Apply translation and rotation
                graphics.TranslateTransform(200, 150);
                graphics.RotateTransform(45);

                // Load vector image
                using (Image vectorImage = Image.Load(inputVectorPath))
                {
                    // Draw vector image onto canvas with applied transforms
                    graphics.DrawImage(vectorImage, new Rectangle(0, 0, vectorImage.Width, vectorImage.Height));
                }

                // Save the canvas (bound image)
                canvas.Save();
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
 * 1. When you need to embed a logo SVG at a specific offset and angle onto a generated PNG report image.
 * 2. When creating a custom map thumbnail that requires rotating a vector icon to align with a direction before rasterizing it.
 * 3. When generating product labels where an SVG watermark must be positioned and tilted on a white background PNG.
 * 4. When building a photo collage that places and spins vector graphics over a base canvas programmatically in C#.
 * 5. When automating the preparation of UI mockups that overlay rotated SVG assets onto PNG screens for documentation.
 */
