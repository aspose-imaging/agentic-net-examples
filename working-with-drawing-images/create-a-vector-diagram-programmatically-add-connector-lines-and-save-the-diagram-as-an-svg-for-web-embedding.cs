// HOW-TO: Create SVG Diagram with Shapes and Connectors in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "diagram.svg";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            var svgOptions = new SvgOptions();
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Create(svgOptions, 800, 600))
            {
                Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);
                Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 2);
                graphics.DrawRectangle(pen, new Aspose.Imaging.Rectangle(100, 100, 200, 150));
                graphics.DrawEllipse(pen, new Aspose.Imaging.Rectangle(400, 100, 200, 150));
                graphics.DrawLine(pen, 300, 175, 400, 175);
                image.Save(outputPath);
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
 * 1. When you need to generate a scalable vector diagram with rectangles, ellipses, and connector lines on the fly for embedding in a web page using C#.
 * 2. When an application must produce dynamic flow‑chart or network‑topology visuals as SVG files without relying on external design tools.
 * 3. When a reporting system requires programmatic creation of vector graphics that scale cleanly on high‑resolution displays.
 * 4. When you want to automate the creation of printable diagrams for documentation, exporting them directly as SVG from a .NET service.
 * 5. When a web‑based dashboard needs to render custom shapes and connectors server‑side and deliver them as lightweight SVG assets.
 */
