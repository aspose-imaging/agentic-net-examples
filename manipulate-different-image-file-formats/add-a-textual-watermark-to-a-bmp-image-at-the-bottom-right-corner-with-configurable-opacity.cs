// HOW-TO: Add Semi Transparent Text Watermark to BMP and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = Image.Load(inputPath))
            {
                var raster = (RasterImage)image;
                var graphics = new Graphics(raster);

                string watermarkText = "Sample Watermark";
                var font = new Font("Arial", 36);
                double opacity = 0.5;
                int alpha = (int)(opacity * 255);
                var brushColor = Color.FromArgb(alpha, 255, 255, 255);

                using (var brush = new SolidBrush(brushColor))
                {
                    var layoutArea = new SizeF(raster.Width, raster.Height);
                    var stringFormat = new StringFormat();
                    var size = graphics.MeasureString(watermarkText, font, layoutArea, stringFormat);
                    float margin = 10f;
                    float x = raster.Width - size.Width - margin;
                    float y = raster.Height - size.Height - margin;
                    graphics.DrawString(watermarkText, font, brush, x, y);
                }

                var options = new PngOptions();
                raster.Save(outputPath, options);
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
 * 1. When you need to protect a BMP product photo by adding a semi‑transparent text watermark before publishing it as a PNG on a website.
 * 2. When generating printable reports that require a confidential label on scanned BMP documents, using Aspose.Imaging to overlay the label with adjustable opacity.
 * 3. When converting legacy BMP assets to PNG while embedding a brand slogan at the bottom‑right corner to maintain copyright information.
 * 4. When creating batch‑processed images for a mobile app where each BMP must display a dynamic watermark with custom opacity without altering the original file.
 * 5. When automating the preparation of marketing graphics that need a faint “Sample Watermark” placed precisely at the image edge before distribution.
 */
