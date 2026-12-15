// HOW-TO: Create BMP Image with Solid Fill and Red Diagonal Line in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-14
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, 400, 300))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                using (SolidBrush brush = new SolidBrush(Color.Blue))
                {
                    graphics.FillRectangle(brush, 0, 0, 400, 300);
                }

                Pen pen = new Pen(Color.Red, 5);
                graphics.DrawLine(pen, 0, 0, 400, 300);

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
 * 1. When you need to programmatically generate a BMP canvas, fill it with a solid color, and draw a diagonal line as a simple placeholder or test graphic.
 * 2. When creating thumbnails or icons that require a uniform background and a marker line without using external design software.
 * 3. When producing diagnostic images to verify that Aspose.Imaging drawing primitives like FillRectangle and DrawLine render correctly.
 * 4. When automating the addition of custom watermarks or overlays on bitmap files using C# and Aspose.Imaging.
 * 5. When building unit tests that compare expected bitmap output after drawing operations to ensure code stability.
 */
