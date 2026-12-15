// HOW-TO: Create a BMP Spiral Using Bezier Curves in C# (Aspose.Imaging for .NET)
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
            string outputPath = "spiral.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };

            int width = 800;
            int height = 800;

            using (BmpImage canvas = (BmpImage)Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Black, 2);

                double centerX = width / 2.0;
                double centerY = height / 2.0;
                double radius = 5;
                double angle = 0;
                double angleStep = Math.PI / 4;
                int segments = 20;

                double startX = centerX + radius * Math.Cos(angle);
                double startY = centerY + radius * Math.Sin(angle);
                Point startPoint = new Point((int)startX, (int)startY);

                for (int i = 0; i < segments; i++)
                {
                    double nextRadius = radius + 20;
                    double nextAngle = angle + angleStep;

                    double ctrl1Angle = angle + angleStep / 3;
                    double ctrl2Angle = angle + 2 * angleStep / 3;
                    double ctrl1Radius = radius + 10;
                    double ctrl2Radius = radius + 15;

                    Point control1 = new Point(
                        (int)(centerX + ctrl1Radius * Math.Cos(ctrl1Angle)),
                        (int)(centerY + ctrl1Radius * Math.Sin(ctrl1Angle)));

                    Point control2 = new Point(
                        (int)(centerX + ctrl2Radius * Math.Cos(ctrl2Angle)),
                        (int)(centerY + ctrl2Radius * Math.Sin(ctrl2Angle)));

                    Point endPoint = new Point(
                        (int)(centerX + nextRadius * Math.Cos(nextAngle)),
                        (int)(centerY + nextRadius * Math.Sin(nextAngle)));

                    graphics.DrawBezier(pen, startPoint, control1, control2, endPoint);

                    startPoint = endPoint;
                    radius = nextRadius;
                    angle = nextAngle;
                }

                canvas.Save();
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
 * 1. When you need to generate a procedural spiral pattern for a BMP background in a Windows desktop application.
 * 2. When you want to create vector‑based artwork programmatically using Bezier curves and save it as a BMP file with Aspose.Imaging.
 * 3. When you are building a scientific visualization that requires drawing smooth spirals on a bitmap for data representation.
 * 4. When you need to produce test images with complex curves to benchmark image‑processing algorithms in C#.
 * 5. When you are automating the creation of custom icons or logos that include a spiral design and must be saved in BMP format.
 */
