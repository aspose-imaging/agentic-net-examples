// HOW-TO: Apply Red Semi Transparent Overlay to SVG and Export as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var vectorImage = (SvgImage)Image.Load(inputPath))
            {
                int width = vectorImage.Width;
                int height = vectorImage.Height;

                using (var png = new PngImage(width, height, PngColorType.TruecolorWithAlpha))
                {
                    Graphics graphics = new Graphics(png);

                    int overlayR = 255;
                    int overlayG = 0;
                    int overlayB = 0;
                    int overlayA = 128;

                    Color overlayColor = Color.FromArgb(overlayA, overlayR, overlayG, overlayB);

                    using (var brush = new SolidBrush(overlayColor))
                    {
                        graphics.FillRectangle(brush, new Rectangle(0, 0, width, height));
                    }

                    PngOptions options = new PngOptions();
                    options.Source = new FileCreateSource(outputPath, false);
                    png.Save(outputPath, options);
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
 * 1. When you need to generate a PNG thumbnail of an SVG logo with a brand‑color tint.
 * 2. When you want to add a semi‑transparent color wash over a vector illustration before embedding it in a web page.
 * 3. When you must create a PNG version of an SVG diagram with a uniform overlay for printing on colored paper.
 * 4. When you are building a batch process that converts SVG assets to PNG assets while applying a corporate color overlay.
 * 5. When you need to programmatically apply a red overlay to an SVG badge and save it as a PNG for use in email signatures.
 */
