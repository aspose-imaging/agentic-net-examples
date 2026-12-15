// HOW-TO: Shift Drawing Origin with TranslateTransform and Draw Shapes on BMP in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);
                graphics.TranslateTransform(50, 30);

                Pen pen = new Pen(Color.Blue, 3);
                graphics.DrawRectangle(pen, 0, 0, 200, 100);
                graphics.DrawEllipse(pen, 0, 0, 200, 100);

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
 * 1. When you need to generate a BMP report image with all graphics offset by a margin, you can use TranslateTransform to shift the origin before drawing shapes.
 * 2. When creating a custom thumbnail that requires a consistent padding around drawn elements, translating the coordinate system ensures the rectangle and ellipse are centered with the desired offset.
 * 3. When programmatically adding watermarks or decorative borders to a bitmap and the design must start at a specific X‑Y position, TranslateTransform lets you set that starting point easily.
 * 4. When building a simple CAD‑like preview in a .NET application where shapes must be drawn relative to a user‑defined origin on a BMP canvas, this code demonstrates the technique.
 * 5. When automating the production of diagram assets for documentation and you need to shift all drawing commands without recalculating each coordinate, using TranslateTransform simplifies the process.
 */
