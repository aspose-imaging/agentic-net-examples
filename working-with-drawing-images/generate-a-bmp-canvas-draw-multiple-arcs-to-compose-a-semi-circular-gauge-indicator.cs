// HOW-TO: Create a BMP Semi‑Circular Gauge With Colored Arcs In C# (Aspose.Imaging for .NET)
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
        try
        {
            string outputPath = "gauge.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions bmpOptions = new BmpOptions() { Source = source };

            int width = 400;
            int height = 200;

            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                Rectangle outerRect = new Rectangle(10, 10, width - 20, (height - 10) * 2);

                Pen backgroundPen = new Pen(Color.LightGray, 20);
                graphics.DrawArc(backgroundPen, outerRect, 180, 180);

                Pen redPen = new Pen(Color.Red, 20);
                graphics.DrawArc(redPen, outerRect, 180, 60);

                Pen greenPen = new Pen(Color.Green, 20);
                graphics.DrawArc(greenPen, outerRect, 240, 60);

                Pen bluePen = new Pen(Color.Blue, 20);
                graphics.DrawArc(bluePen, outerRect, 300, 60);

                canvas.Save();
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
 * 1. When you need to generate a lightweight BMP image that visualizes a speedometer‑style gauge for an embedded dashboard.
 * 2. When you want to programmatically draw colored arc segments to represent different value ranges (e.g., low, medium, high) in a monitoring UI.
 * 3. When you require a server‑side solution to create semi‑circular gauge indicators without relying on external graphics libraries.
 * 4. When you need to export a custom gauge as a BMP file for legacy systems that only support the BMP format.
 * 5. When you are building a reporting tool that includes semi‑circular progress indicators rendered directly in C#.
 */
