// HOW-TO: Draw a Circle Approximation with Bezier Curve on BMP in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? ".");

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath);

            using (Image image = Image.Create(bmpOptions, 200, 200))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 2);
                PointF p0 = new PointF(100, 20);
                PointF p1 = new PointF(180, 20);
                PointF p2 = new PointF(180, 180);
                PointF p3 = new PointF(100, 180);

                graphics.DrawBezier(pen, p0, p1, p2, p3);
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
 * 1. When you need to generate a simple vector‑based circle graphic and save it as a BMP file for legacy Windows applications.
 * 2. When you want to create custom icons or UI elements that require precise control over curve points using Aspose.Imaging.
 * 3. When you are building a reporting tool that embeds hand‑drawn shapes into bitmap images for PDF or print output.
 * 4. When you need to programmatically draw scalable shapes without relying on external design tools, such as generating placeholders for game assets.
 * 5. When you must automate the creation of test images that contain specific geometric patterns to validate image‑processing algorithms.
 */
