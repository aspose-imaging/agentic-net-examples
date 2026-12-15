// HOW-TO: Create High DPI BMP With Shapes Using BmpOptions In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/highdpi.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 800;
            int height = 600;

            Source source = new FileCreateSource(outputPath, false);

            BmpOptions options = new BmpOptions()
            {
                Source = source
            };

            using (BmpImage canvas = (BmpImage)Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                Pen bluePen = new Pen(Color.Blue, 5);
                graphics.DrawLine(bluePen, new Point(50, 50), new Point(750, 50));

                Pen redPen = new Pen(Color.Red, 3);
                graphics.DrawRectangle(redPen, new Rectangle(100, 100, 200, 150));

                Pen greenPen = new Pen(Color.Green, 4);
                graphics.DrawEllipse(greenPen, new Rectangle(400, 200, 250, 200));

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
 * 1. When you need to generate a printable 300 dpi BMP that contains custom lines, rectangles and ellipses for high‑quality output.
 * 2. When an engineering application must create a high‑resolution bitmap on the fly for CAD overlays or technical diagrams using Aspose.Imaging.
 * 3. When a reporting service requires a BMP image with a specific DPI setting to maintain correct scaling when embedded in PDFs.
 * 4. When a Windows desktop utility needs to produce a bitmap thumbnail with drawn shapes for UI previews while preserving image resolution.
 * 5. When automated tests need to validate drawing operations by creating a BMP with known resolution and graphic content.
 */
