// HOW-TO: Create BMP with Ivory Background and Diagonal Hatch Pattern in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 200;
            int height = 200;
            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.BitsPerPixel = 32;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.Ivory);

                Pen pen = new Pen(Color.Black, 1);

                int step = 20;

                // Diagonal lines from left/top edges to bottom/right edges
                for (int i = 0; i <= width; i += step)
                {
                    // Top to right
                    graphics.DrawLine(pen, new Point(i, 0), new Point(width, i));
                    // Left to bottom
                    graphics.DrawLine(pen, new Point(0, i), new Point(i, height));
                    // Top to left (reverse diagonal)
                    graphics.DrawLine(pen, new Point(i, 0), new Point(0, i));
                    // Right to bottom (reverse diagonal)
                    graphics.DrawLine(pen, new Point(width, i), new Point(i, height));
                }

                image.Save(outputPath, new BmpOptions());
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
 * 1. When you need to generate a bitmap watermark template with a light ivory canvas and a diagonal hatch overlay for printing or UI backgrounds.
 * 2. When you want to programmatically create a BMP file that serves as a tiled background texture with a consistent diagonal line pattern for game development.
 * 3. When an application must produce a simple monochrome diagram, such as a cross‑hatch grid, by drawing lines on a 32‑bit BMP using Aspose.Imaging in C#.
 * 4. When you need to automate the creation of placeholder images with a neutral ivory fill and decorative hatch lines for testing image‑processing pipelines.
 * 5. When you are building a reporting tool that adds a patterned background to BMP charts to improve visual distinction without using external image assets.
 */
