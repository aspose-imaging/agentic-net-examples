// HOW-TO: Create BMP Progress Ring with Nested Arcs in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "output/progress_ring.bmp";
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        try
        {
            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (var image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 5);

                int centerX = width / 2;
                int centerY = height / 2;
                int maxRadius = Math.Min(width, height) / 2 - 10;
                int arcCount = 5;

                for (int i = 0; i < arcCount; i++)
                {
                    int radius = maxRadius - i * 10;
                    if (radius <= 0) break;

                    Rectangle rect = new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2);
                    graphics.DrawArc(pen, rect, 0, 270);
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
 * 1. When you need to generate a static BMP file that visualizes a circular progress indicator for reports or dashboards.
 * 2. When you want to programmatically draw multiple concentric arcs to represent different completion levels in a Windows desktop application.
 * 3. When you require a lightweight image format like BMP for embedding a progress ring in legacy systems that do not support PNG or SVG.
 * 4. When you are creating custom UI assets and need to control arc thickness, color, and radius directly from C# code.
 * 5. When you need to automate the production of progress‑ring graphics for batch processing or automated testing of image‑rendering pipelines.
 */
