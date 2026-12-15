// HOW-TO: Generate BMP Image with Semi Transparent Rectangle Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 3);
                int rectX = 50, rectY = 50, rectWidth = 100, rectHeight = 100;
                graphics.DrawRectangle(pen, rectX, rectY, rectWidth, rectHeight);

                Aspose.Imaging.Color semiTransparent = Aspose.Imaging.Color.FromArgb(128, 255, 0, 0);
                using (SolidBrush brush = new SolidBrush(semiTransparent))
                {
                    graphics.FillRectangle(brush, rectX, rectY, rectWidth, rectHeight);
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
 * 1. When you need to create a BMP file that contains a rectangle with a specific border color and a semi‑transparent fill for overlay graphics in a Windows desktop application.
 * 2. When generating report charts or badges where a partially opaque shape must be drawn on a bitmap before embedding it into PDFs or Word documents.
 * 3. When building a game UI element that requires a BMP sprite with an alpha‑blended rectangle to simulate lighting or selection highlights.
 * 4. When converting vector‑style annotations into raster BMP images for legacy systems that only accept non‑compressed bitmap files.
 * 5. When automating the creation of watermark templates that use a colored rectangle with adjustable opacity to protect images without obscuring the background.
 */
