// HOW-TO: Create SVG From PNG With 2px Stroke Border In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Svg.Graphics;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/input.png";
        string outputPath = "Output/output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage png = (RasterImage)Image.Load(inputPath))
            {
                int width = png.Width;
                int height = png.Height;

                SvgGraphics2D graphics = new SvgGraphics2D(width, height, 96);
                Pen pen = new Pen(Color.Black);
                pen.Width = 2;
                graphics.DrawRectangle(pen, 0, 0, width, height);
                graphics.DrawImage(png, new Point(0, 0));

                using (SvgImage svgImage = graphics.EndRecording())
                {
                    svgImage.Save(outputPath);
                }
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
 * 1. When you need to embed a raster PNG into a scalable SVG for responsive web design while adding a consistent 2‑pixel outline.
 * 2. When generating vector assets from user‑uploaded PNG logos and you want to ensure a uniform border thickness for branding guidelines.
 * 3. When converting bitmap images to SVG format for printing workflows and you must preserve a precise stroke width around the image.
 * 4. When creating diagrammatic reports that combine raster screenshots with vector shapes, requiring a 2‑pixel stroke to highlight the image area.
 * 5. When automating batch processing of PNG files into SVG files with a defined border using Aspose.Imaging in a C# application.
 */
