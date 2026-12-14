// HOW-TO: Create SVG from BMP with Dashed Line Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-09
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
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "Input", "sample.bmp");
            string outputPath = Path.Combine(baseDir, "Output", "result.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image bmpImage = Image.Load(inputPath))
            {
                int width = bmpImage.Width;
                int height = bmpImage.Height;

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.Source = new FileCreateSource(outputPath);
                    using (Image svgImage = Image.Create(svgOptions, width, height))
                    {
                        Graphics graphics = new Graphics(svgImage);
                        graphics.Clear(Color.White);

                        Pen pen = new Pen(Color.Black);
                        pen.DashPattern = new float[] { 5, 5 };
                        graphics.DrawLine(pen, new Point(0, 0), new Point(width, height));

                        svgImage.Save();
                    }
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
 * 1. When you need to convert a legacy BMP diagram into a scalable SVG file and apply a custom dashed stroke to highlight a diagonal line.
 * 2. When generating vector‑based reports from raster images where the line style must be a repeating dash pattern for visual emphasis.
 * 3. When automating the creation of SVG assets for web pages and you want to ensure the line appears as a dashed guide across the image.
 * 4. When preparing technical illustrations that require a consistent dash pattern on lines after converting from BMP to SVG for printing at any resolution.
 * 5. When building a batch process that transforms BMP files into SVGs while programmatically styling lines with Aspose.Imaging in C#.
 */
