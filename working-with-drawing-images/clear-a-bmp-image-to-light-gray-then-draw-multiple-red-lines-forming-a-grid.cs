// HOW-TO: Create Light Gray BMP with Red Grid Lines in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output\\grid.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            int width = 400;
            int height = 400;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.FromArgb(211, 211, 211));

                Pen redPen = new Pen(Aspose.Imaging.Color.Red, 1);
                int step = 50;
                for (int x = 0; x <= width; x += step)
                {
                    graphics.DrawLine(redPen, x, 0, x, height);
                }
                for (int y = 0; y <= height; y += step)
                {
                    graphics.DrawLine(redPen, 0, y, width, y);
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
 * 1. When you need to generate a plain BMP background and overlay a red grid for a game board or UI layout preview.
 * 2. When creating printable graph paper or engineering schematics where a light‑gray canvas with evenly spaced red lines is required.
 * 3. When producing test images for computer‑vision algorithms that need a known pattern of vertical and horizontal lines on a BMP file.
 * 4. When automating the creation of placeholder images for documentation that show a grid structure without using external image editors.
 * 5. When building a custom mapping or spreadsheet visualizer that programmatically draws a grid onto a BMP using Aspose.Imaging in C#.
 */
