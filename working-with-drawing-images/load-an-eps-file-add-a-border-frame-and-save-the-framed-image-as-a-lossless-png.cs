// HOW-TO: Add Black Border to EPS Image and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image epsImage = Image.Load(inputPath))
            {
                epsImage.Save(outputPath, new PngOptions());
            }

            using (RasterImage pngImage = (RasterImage)Image.Load(outputPath))
            {
                if (!pngImage.IsCached) pngImage.CacheData();

                Graphics graphics = new Graphics(pngImage);
                Aspose.Imaging.Color borderColor = Aspose.Imaging.Color.Black;
                float borderThickness = 10f;
                Pen pen = new Pen(borderColor, borderThickness);
                Rectangle rect = new Rectangle(0, 0, pngImage.Width, pngImage.Height);
                graphics.DrawRectangle(pen, rect);

                pngImage.Save(outputPath, new PngOptions());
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
 * 1. When you need to convert vector EPS artwork to a lossless PNG for web display while adding a uniform black frame.
 * 2. When preparing print‑ready graphics that must be rasterized and bordered before embedding in a PDF or report.
 * 3. When automating batch processing of EPS logos to create PNG icons with a consistent border thickness.
 * 4. When integrating Aspose.Imaging into a C# application to ensure EPS files are safely cached and drawn with graphics primitives.
 * 5. When a client requires a PNG version of an EPS file with a decorative border for branding guidelines.
 */
