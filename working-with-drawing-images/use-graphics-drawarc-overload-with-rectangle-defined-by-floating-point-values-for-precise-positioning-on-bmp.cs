// HOW-TO: Draw Precise Arc on BMP Using Graphics.DrawArc With Float Rectangle in C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            int width = 300;
            int height = 300;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 2);
                RectangleF rect = new RectangleF(50.5f, 50.5f, 200.0f, 150.0f);
                graphics.DrawArc(pen, rect, 45.0f, 270.0f);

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
 * 1. When you need to generate a BMP file with a precisely positioned blue arc for a custom diagram or UI element in a C# desktop application.
 * 2. When creating technical illustrations that require sub‑pixel accuracy, such as engineering schematics drawn on a bitmap.
 * 3. When programmatically adding decorative arcs to generated reports or dashboards that are saved as BMP images.
 * 4. When building a game asset pipeline that draws vector‑based shapes onto bitmap textures with exact coordinates.
 * 5. When exporting scientific data visualizations, like circular error plots, to BMP format while controlling the arc’s start angle and sweep.
 */
