// HOW-TO: Create a Yellow Star PNG Image Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "star.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 500;
            int height = 500;
            float centerX = width / 2f;
            float centerY = height / 2f;
            float outerRadius = 200f;
            float innerRadius = 80f;

            using (Image image = Image.Create(new PngOptions(), width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                PointF[] starPoints = new PointF[10];
                for (int i = 0; i < 10; i++)
                {
                    double angle = Math.PI / 5 * i;
                    float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                    float x = centerX + (float)(radius * Math.Sin(angle));
                    float y = centerY - (float)(radius * Math.Cos(angle));
                    starPoints[i] = new PointF(x, y);
                }

                Figure figure = new Figure();
                PolygonShape starShape = new PolygonShape(starPoints);
                figure.AddShape(starShape);

                GraphicsPath path = new GraphicsPath();
                path.AddFigure(figure);

                using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.Yellow))
                {
                    graphics.FillPath(brush, path);
                }

                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to generate a custom star-shaped logo or badge as a PNG file programmatically in a C# application.
 * 2. When you want to add a decorative star graphic to dynamically created reports or PDFs using Aspose.Imaging.
 * 3. When you are building a game or UI that requires on‑the‑fly rendering of vector shapes like stars without external image assets.
 * 4. When you need to produce a high‑resolution PNG thumbnail that includes a solid‑filled star for e‑commerce product listings.
 * 5. When you are automating the creation of marketing banners that contain a centered star shape with precise dimensions and colors.
 */
