// HOW-TO: How to Draw Inset Rectangle Border on BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, 300, 200))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Black, 5);
                pen.Alignment = PenAlignment.Inset;

                graphics.DrawRectangle(pen, new Rectangle(50, 50, 200, 150));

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
 * 1. When you need to generate a BMP report thumbnail with a precisely positioned inner border for visual emphasis.
 * 2. When creating printable forms where the rectangle outline must stay inside the shape to avoid clipping on the page edges.
 * 3. When developing a UI component that overlays an inset rectangle on a bitmap to indicate a selectable area without altering the outer dimensions.
 * 4. When converting vector‑like shapes to raster BMP files while preserving exact border alignment for CAD or engineering diagrams.
 * 5. When automating batch image processing to add consistent inset borders around images for branding or watermarking purposes.
 */
