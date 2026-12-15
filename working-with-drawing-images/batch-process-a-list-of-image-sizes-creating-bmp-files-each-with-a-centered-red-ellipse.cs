// HOW-TO: Generate BMP Images with Centered Red Ellipse for Multiple Sizes in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var sizes = new List<(int width, int height)>
            {
                (200, 200),
                (300, 150),
                (400, 300)
            };

            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            foreach (var (width, height) in sizes)
            {
                string outputPath = Path.Combine(outputFolder, $"ellipse_{width}x{height}.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var bmpOptions = new BmpOptions();
                bmpOptions.Source = new FileCreateSource(outputPath, false);

                using (Image image = Image.Create(bmpOptions, width, height))
                {
                    var graphics = new Graphics(image);
                    graphics.Clear(Color.White);

                    float size = Math.Min(width, height);
                    float x = (width - size) / 2f;
                    float y = (height - size) / 2f;
                    var rect = new RectangleF(x, y, size, size);

                    Pen pen = new Pen(Color.Red, 5);
                    graphics.DrawEllipse(pen, rect);

                    image.Save();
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
 * 1. When you need to create a set of placeholder BMP files of different dimensions with a red ellipse for UI mock‑ups or testing image‑loading logic.
 * 2. When an automated build process must produce sample graphics for documentation, showing how a red ellipse scales across various image resolutions.
 * 3. When a reporting tool requires dynamically generated BMP charts that include a centered red circle as a visual marker for each chart size.
 * 4. When a game‑development pipeline needs batch‑generated texture assets in BMP format with a consistent red ellipse to verify sprite alignment.
 * 5. When a web service creates thumbnail previews in BMP format and you want to embed a centered red ellipse to indicate a watermark or focus area for each size.
 */
