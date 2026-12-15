// HOW-TO: Draw a Smooth Bezier Curve on a BMP Image in C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 2);

                Point p1 = new Point(50, 250);
                Point p2 = new Point(150, 50);
                Point p3 = new Point(250, 250);
                Point p4 = new Point(350, 50);

                graphics.DrawBezier(pen, p1, p2, p3, p4);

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
 * 1. When you need to generate a BMP file that visualizes a custom smooth curve for diagramming or UI mock‑ups.
 * 2. When you want to programmatically create vector‑style graphics, such as signatures or waveforms, and save them as raster BMP images.
 * 3. When you must render high‑precision Bezier paths using Point structures for CAD‑like drawings in a .NET application.
 * 4. When you are building a report generator that includes decorative curved lines and requires exact pixel dimensions.
 * 5. When you need to automate the creation of test images with specific geometric shapes for image‑processing algorithm validation.
 */
