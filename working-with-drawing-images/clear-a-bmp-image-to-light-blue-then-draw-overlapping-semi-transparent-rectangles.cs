// HOW-TO: Create Light Blue BMP and Draw Overlapping Semi Transparent Rectangles in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(string.IsNullOrEmpty(outputDir) ? "." : outputDir);

            int width = 400;
            int height = 300;

            BmpOptions bmpOptions = new BmpOptions
            {
                Source = new FileCreateSource(outputPath, false)
            };

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                Aspose.Imaging.Color lightBlue = Aspose.Imaging.Color.FromArgb(255, 173, 216, 230);
                graphics.Clear(lightBlue);

                // First semi‑transparent rectangle (red)
                using (SolidBrush brush1 = new SolidBrush(Aspose.Imaging.Color.FromArgb(128, 255, 0, 0)))
                {
                    graphics.FillRectangle(brush1, 50, 50, 200, 150);
                }

                // Second semi‑transparent rectangle (green)
                using (SolidBrush brush2 = new SolidBrush(Aspose.Imaging.Color.FromArgb(128, 0, 255, 0)))
                {
                    graphics.FillRectangle(brush2, 150, 100, 200, 150);
                }

                image.Save();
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
 * 1. When you need to generate a BMP background with a specific solid color before adding graphics, such as a light‑blue canvas for a UI mockup.
 * 2. When you want to overlay semi‑transparent colored shapes on an image to illustrate layering effects or highlight regions in a report.
 * 3. When creating placeholder images for testing image‑processing pipelines that require BMP format with alpha‑blended rectangles.
 * 4. When building a simple graphics editor that lets users draw translucent shapes on a solid‑color background without using external libraries.
 * 5. When producing visual assets for documentation where overlapping red and green rectangles demonstrate blend modes on a BMP file.
 */
