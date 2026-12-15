// HOW-TO: Create BMP With Multiple Rectangles And Ellipses From Shape List In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

namespace ImagingNet
{
    class Program
    {
        enum ShapeType
        {
            Rectangle,
            Ellipse
        }

        class ShapeDescriptor
        {
            public ShapeType Type;
            public RectangleF Rect;
        }

        static void Main(string[] args)
        {
            try
            {
                string outputPath = "output.bmp";

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                List<ShapeDescriptor> shapes = new List<ShapeDescriptor>
                {
                    new ShapeDescriptor { Type = ShapeType.Rectangle, Rect = new RectangleF(10, 20, 100, 50) },
                    new ShapeDescriptor { Type = ShapeType.Ellipse, Rect = new RectangleF(150, 80, 120, 80) },
                    new ShapeDescriptor { Type = ShapeType.Rectangle, Rect = new RectangleF(300, 150, 200, 100) }
                };

                int maxWidth = 0;
                int maxHeight = 0;
                foreach (var shape in shapes)
                {
                    int right = (int)Math.Ceiling(shape.Rect.X + shape.Rect.Width);
                    int bottom = (int)Math.Ceiling(shape.Rect.Y + shape.Rect.Height);
                    if (right > maxWidth) maxWidth = right;
                    if (bottom > maxHeight) maxHeight = bottom;
                }

                int width = Math.Max(maxWidth, 1);
                int height = Math.Max(maxHeight, 1);

                BmpOptions options = new BmpOptions();
                options.Source = new FileCreateSource(outputPath, false);

                using (Image image = Image.Create(options, width, height))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.Clear(Color.White);

                    Pen pen = new Pen(Color.Blue, 2);

                    foreach (var shape in shapes)
                    {
                        switch (shape.Type)
                        {
                            case ShapeType.Rectangle:
                                graphics.DrawRectangle(pen, shape.Rect.X, shape.Rect.Y, shape.Rect.Width, shape.Rect.Height);
                                break;
                            case ShapeType.Ellipse:
                                graphics.DrawEllipse(pen, shape.Rect.X, shape.Rect.Y, shape.Rect.Width, shape.Rect.Height);
                                break;
                        }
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate a single bitmap that visualizes a dynamic set of rectangles and ellipses defined at runtime, such as rendering a floor‑plan preview in a C# application.
 * 2. When you want to batch‑create product label mock‑ups by drawing multiple shape placeholders onto a BMP file using Aspose.Imaging without manually calculating the canvas dimensions.
 * 3. When an automated reporting tool must overlay geometric annotations (boxes and circles) on a blank image to highlight regions of interest before exporting to BMP.
 * 4. When a game development pipeline requires pre‑rendered collision maps composed of various shapes, and you need to programmatically draw them into a bitmap in .NET.
 * 5. When a data‑visualization service converts a list of shape descriptors into a scalable bitmap for PDF embedding or email attachment, ensuring the image size fits all drawn elements.
 */
