// HOW-TO: Create a Custom Logo with Rectangles and Ellipses in BMP Using C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/logo.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 200;
            int height = 200;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            bmpOptions.BitsPerPixel = 32;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                using (SolidBrush rectBrush = new SolidBrush(Color.Red))
                {
                    graphics.FillRectangle(rectBrush, 20, 20, 160, 80);
                }

                Pen rectPen = new Pen(Color.Black, 2);
                graphics.DrawRectangle(rectPen, 20, 20, 160, 80);

                Pen ellipsePen = new Pen(Color.Blue, 3);
                graphics.DrawEllipse(ellipsePen, 50, 120, 100, 60);

                using (SolidBrush ellipseBrush = new SolidBrush(Color.Green))
                {
                    graphics.FillEllipse(ellipseBrush, 70, 130, 60, 40);
                }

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
 * 1. When you need to programmatically generate a simple company logo as a BMP file for embedding in legacy Windows applications.
 * 2. When you want to create a placeholder image with colored rectangles and ellipses for UI mockups or testing image pipelines.
 * 3. When you must produce a high‑color (32‑bit) bitmap with custom shapes for printing or documentation purposes without using external design tools.
 * 4. When an automated report generator requires drawing basic geometric graphics directly onto a BMP before saving it to disk.
 * 5. When you are building a batch process that adds branding elements, such as colored shapes, to a set of images using Aspose.Imaging in C#.
 */
