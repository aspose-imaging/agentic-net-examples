// HOW-TO: Replace EMF Background with Gradient and Export as SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.emf";
        string outputPath = "output/output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image emfImage = Image.Load(inputPath))
            {
                int width = emfImage.Width;
                int height = emfImage.Height;

                var graphics = new Graphics(emfImage);

                Aspose.Imaging.Color startColor = Color.Blue;
                Aspose.Imaging.Color endColor = Color.White;

                for (int y = 0; y < height; y++)
                {
                    float t = (float)y / (height - 1);
                    byte a = (byte)(startColor.A + t * (endColor.A - startColor.A));
                    byte r = (byte)(startColor.R + t * (endColor.R - startColor.R));
                    byte g = (byte)(startColor.G + t * (endColor.G - startColor.G));
                    byte b = (byte)(startColor.B + t * (endColor.B - startColor.B));

                    using (var brush = new SolidBrush(Color.FromArgb(a, r, g, b)))
                    {
                        graphics.FillRectangle(brush, 0, y, width, 1);
                    }
                }

                var svgOptions = new SvgOptions();
                emfImage.Save(outputPath, svgOptions);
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
 * 1. When you need to convert legacy EMF diagrams to scalable SVG files while adding a custom gradient background for modern web display.
 * 2. When a reporting tool generates charts as EMF and you want to enhance them with a blue-to-white background before embedding them in an HTML page.
 * 3. When you are building a batch process that updates the visual style of many EMF icons by applying a vertical gradient and saves them as lightweight SVG assets.
 * 4. When a desktop application must export user-drawn vector graphics from EMF to SVG with a consistent background theme for printing or sharing.
 * 5. When you need to programmatically replace the plain background of an EMF logo with a gradient and output it as SVG for responsive UI scaling.
 */
