// HOW-TO: Create a Simple House Icon BMP with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/house.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen blackPen = new Pen(Color.Black);

                // House body
                float houseX = 50f;
                float houseY = 80f;
                float houseWidth = 100f;
                float houseHeight = 80f;
                RectangleF houseRect = new RectangleF(houseX, houseY, houseWidth, houseHeight);
                graphics.DrawRectangle(blackPen, houseRect);
                using (SolidBrush houseBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(houseBrush, houseRect);
                }

                // Roof
                PointF left = new PointF(houseX, houseY);
                PointF right = new PointF(houseX + houseWidth, houseY);
                PointF peak = new PointF(houseX + houseWidth / 2f, houseY - 50f);
                graphics.DrawLine(blackPen, left, peak);
                graphics.DrawLine(blackPen, peak, right);
                graphics.DrawLine(blackPen, right, left);
                using (SolidBrush roofBrush = new SolidBrush(Color.Brown))
                {
                    graphics.FillPolygon(roofBrush, new PointF[] { left, peak, right });
                }

                // Chimney
                float chimneyX = houseX + houseWidth - 30f;
                float chimneyY = houseY - 50f;
                float chimneyWidth = 20f;
                float chimneyHeight = 30f;
                RectangleF chimneyRect = new RectangleF(chimneyX, chimneyY, chimneyWidth, chimneyHeight);
                graphics.DrawRectangle(blackPen, chimneyRect);
                using (SolidBrush chimneyBrush = new SolidBrush(Color.DarkGray))
                {
                    graphics.FillRectangle(chimneyBrush, chimneyRect);
                }

                // Save the image (file is already bound to the source)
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
 * 1. When you need to generate a placeholder house illustration for a real‑estate web page without using external image files.
 * 2. When you want to programmatically create a BMP badge or icon for a desktop application’s UI.
 * 3. When you need to produce a simple schematic for a building layout preview in a construction‑management tool.
 * 4. When you are testing drawing primitives such as rectangles, lines, and polygons in Aspose.Imaging before handling more complex graphics.
 * 5. When you must generate a lightweight BMP asset for embedded systems that only support basic bitmap images.
 */
