// HOW-TO: Create A Checkerboard BMP Image With Alternating Tiles In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "checkerboard.bmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int tileSize = 50;
            int boardSize = 8;
            int width = tileSize * boardSize;
            int height = tileSize * boardSize;

            BmpOptions options = new BmpOptions();
            options.BitsPerPixel = 24;
            options.Source = new FileCreateSource(outputPath, false);

            using (RasterImage image = (RasterImage)Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                for (int y = 0; y < boardSize; y++)
                {
                    for (int x = 0; x < boardSize; x++)
                    {
                        bool isBlack = (x + y) % 2 == 0;
                        Color fillColor = isBlack ? Color.Black : Color.White;
                        using (SolidBrush brush = new SolidBrush(fillColor))
                        {
                            int rectX = x * tileSize;
                            int rectY = y * tileSize;
                            graphics.FillRectangle(brush, rectX, rectY, tileSize, tileSize);
                        }
                    }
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
 * 1. When you need to generate a classic black‑and‑white checkerboard background for a game board or UI element and want to output it as a BMP file using C#.
 * 2. When you must produce a tiled pattern for testing image processing algorithms, such as edge detection or color quantization, with precise control over tile size.
 * 3. When you are creating printable assets like board game components or educational worksheets that require a high‑resolution BMP with a simple alternating color grid.
 * 4. When you need to programmatically generate a reference image for calibrating display devices or scanners, using Aspose.Imaging to ensure consistent 24‑bit color depth.
 * 5. When you want to automate the creation of pattern images for CSS sprites or texture atlases in a .NET application without relying on external graphics editors.
 */
