// HOW-TO: Draw a 180 Degree Arc in a 400x200 PNG with C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/arc.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var pngOptions = new PngOptions();

            using (var image = Image.Create(pngOptions, 400, 200))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);
                var pen = new Pen(Color.Black, 2);
                var rect = new Rectangle(0, 0, 400, 200);
                graphics.DrawArc(pen, rect, 45, 180);
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to generate a 400 × 200 PNG badge that includes a 180‑degree arc as a visual progress indicator using Aspose.Imaging in C#.
 * 2. When creating custom chart annotations, such as a half‑circle highlight around a data point, by drawing an arc on a PNG image with the Aspose.Imaging Graphics API.
 * 3. When programmatically producing a simple logo that contains an arc shape without relying on external design software, using C# and Aspose.Imaging.
 * 4. When adding a decorative arc to dynamically generated email thumbnail images to improve visual appeal, saving the result as a PNG file.
 * 5. When building a test image to verify that arcs are rendered correctly in a graphics pipeline, using Aspose.Imaging for .NET to draw and save the PNG.
 */
