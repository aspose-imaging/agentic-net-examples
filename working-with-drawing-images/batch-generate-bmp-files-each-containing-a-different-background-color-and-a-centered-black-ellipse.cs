// HOW-TO: Create Multiple BMP Images with Colored Backgrounds and Centered Ellipse in C# (Aspose.Imaging for .NET)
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
        try
        {
            string outputDirectory = "OutputImages";
            Directory.CreateDirectory(outputDirectory);

            Aspose.Imaging.Color[] backgroundColors = new Aspose.Imaging.Color[]
            {
                Aspose.Imaging.Color.Red,
                Aspose.Imaging.Color.Green,
                Aspose.Imaging.Color.Blue,
                Aspose.Imaging.Color.Yellow,
                Aspose.Imaging.Color.Cyan,
                Aspose.Imaging.Color.Magenta
            };

            int width = 200;
            int height = 200;
            int ellipseMargin = 25; // margin from edges for centered ellipse

            for (int i = 0; i < backgroundColors.Length; i++)
            {
                string fileName = $"ellipse_{i + 1}.bmp";
                string outputPath = Path.Combine(outputDirectory, fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.Source = new FileCreateSource(outputPath, false);

                using (Image canvas = Image.Create(bmpOptions, width, height))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.Clear(backgroundColors[i]);

                    Aspose.Imaging.Pen blackPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 2);
                    Aspose.Imaging.Rectangle ellipseRect = new Aspose.Imaging.Rectangle(ellipseMargin, ellipseMargin, width - 2 * ellipseMargin, height - 2 * ellipseMargin);
                    graphics.DrawEllipse(blackPen, ellipseRect);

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
 * 1. When you need to generate a set of BMP icons with different theme colors and a consistent circular border for a UI skin library.
 * 2. When an automated test suite requires placeholder bitmap files of various background shades to validate image‑processing pipelines.
 * 3. When creating sample assets for a game that uses BMP sprites with colored backgrounds and a centered ellipse as a hit‑box indicator.
 * 4. When producing printable labels where each BMP page must have a distinct background hue and a black ellipse to mark the focal point.
 * 5. When building a batch conversion tool that prepares BMP files with uniform dimensions and a centered shape for downstream OCR or computer‑vision training data.
 */
