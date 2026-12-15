// HOW-TO: Create Multiple BMP Images with Centered Colored Circles in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputDir = "OutputImages";
            Directory.CreateDirectory(outputDir);

            int[] radii = new int[] { 20, 40, 60, 80, 100 };
            Color[] colors = new Color[] { Color.Red, Color.Green, Color.Blue, Color.Yellow, Color.Purple };

            for (int i = 0; i < radii.Length; i++)
            {
                int radius = radii[i];
                int canvasSize = radius * 2 + 20; // margin of 10 on each side
                string outputPath = Path.Combine(outputDir, $"circle_{radius}.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                Source source = new FileCreateSource(outputPath, false);
                BmpOptions options = new BmpOptions() { Source = source };

                using (RasterImage canvas = (RasterImage)Image.Create(options, canvasSize, canvasSize))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.Clear(Color.White);

                    using (SolidBrush brush = new SolidBrush(colors[i]))
                    {
                        int topLeft = (canvasSize - radius * 2) / 2;
                        graphics.FillEllipse(brush, topLeft, topLeft, radius * 2, radius * 2);
                    }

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
 * 1. When you need to generate a series of BMP icons showing circles of varying sizes for UI testing.
 * 2. When creating placeholder graphics for a game level editor that requires different radius markers.
 * 3. When producing sample data sets of simple shapes to benchmark image processing algorithms in C#.
 * 4. When automating the creation of printable stickers with colored circles of specific diameters.
 * 5. When preparing educational material that demonstrates drawing primitives using Aspose.Imaging graphics API.
 */
