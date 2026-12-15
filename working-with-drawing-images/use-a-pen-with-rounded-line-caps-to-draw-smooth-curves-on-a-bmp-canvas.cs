// HOW-TO: Draw Smooth Curved Line with Rounded Caps on BMP in C# (Aspose.Imaging for .NET)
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
        string outputPath = "Output/output.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 5);
                pen.StartCap = Aspose.Imaging.LineCap.Round;
                pen.EndCap = Aspose.Imaging.LineCap.Round;

                PointF[] points = new PointF[]
                {
                    new PointF(50, 250),
                    new PointF(150, 50),
                    new PointF(250, 250),
                    new PointF(350, 50)
                };

                graphics.DrawCurve(pen, points);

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
 * 1. When you need to generate a BMP chart with anti‑aliased curves for a Windows desktop reporting tool.
 * 2. When creating custom icons or UI elements that require smooth, rounded‑cap lines in a bitmap image.
 * 3. When exporting hand‑drawn style diagrams to BMP format for legacy systems that only support bitmap files.
 * 4. When programmatically adding decorative curved borders to scanned documents before saving them as BMP.
 * 5. When building a game asset pipeline that draws spline‑like paths with rounded ends directly into BMP textures.
 */
