// HOW-TO: Create PNG with Gradient Filled Rectangle Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Create(new PngOptions(), 400, 300))
            {
                Graphics graphics = new Graphics(image);

                RectangleF rect = new RectangleF(50, 50, 300, 200);
                RectangleShape rectangleShape = new RectangleShape(rect);
                Figure figure = new Figure();
                figure.AddShape(rectangleShape);
                GraphicsPath path = new GraphicsPath();
                path.AddFigure(figure);

                using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.Blue, Color.Red, 45f))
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
 * 1. When you need to generate a PNG banner that contains a diagonal blue‑to‑red gradient rectangle using Aspose.Imaging’s GraphicsPath and LinearGradientBrush.
 * 2. When you want to programmatically create a custom button background with a gradient‑filled rectangle for a C# desktop application.
 * 3. When you are building a report generator that adds gradient‑filled shapes to charts or diagrams saved as PNG files.
 * 4. When you need to produce dynamic graphics for email newsletters where the rectangle’s size, position, and gradient colors are defined at runtime.
 * 5. When you are automating the creation of UI mock‑ups that require gradient rectangles without manually editing images.
 */
