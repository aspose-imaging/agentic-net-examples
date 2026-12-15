// HOW-TO: How to Clear a BMP and Draw Shapes with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output\\result.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 5);
                graphics.DrawLine(pen, new Point(20, 20), new Point(200, 150));
                graphics.DrawRectangle(pen, new Rectangle(50, 50, 200, 100));
                graphics.DrawEllipse(pen, new Rectangle(300, 50, 150, 150));

                BmpOptions options = new BmpOptions();
                options.BitsPerPixel = 24;
                image.Save(outputPath, options);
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
 * 1. When you need to programmatically erase the contents of an existing BMP file and replace it with a white background before adding new graphics.
 * 2. When you want to overlay vector lines, rectangles, or ellipses onto a BMP image for generating custom diagrams or annotations in a .NET application.
 * 3. When you are creating batch‑processed report images that require a consistent 24‑bit BMP output with drawn shapes for printing or archival.
 * 4. When you must generate simple UI icons or placeholders by drawing basic geometric shapes on a blank BMP canvas in C#.
 * 5. When you need to automate the preparation of BMP assets for a game or simulation, clearing old pixels and drawing new vector elements programmatically.
 */
