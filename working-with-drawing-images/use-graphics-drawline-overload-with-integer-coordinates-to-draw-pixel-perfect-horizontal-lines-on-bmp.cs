// HOW-TO: Draw Pixel‑Perfect Horizontal Lines on BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 200;
            int height = 100;

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, width, height))
            {
                RasterImage raster = (RasterImage)image;

                int[] pixels = new int[width * height];
                int white = Aspose.Imaging.Color.White.ToArgb();
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = white;
                }

                raster.SaveArgb32Pixels(new Rectangle(0, 0, width, height), pixels);

                Graphics graphics = new Graphics(image);
                Pen pen = new Pen(Aspose.Imaging.Color.Black, 1);

                for (int y = 0; y < height; y++)
                {
                    graphics.DrawLine(pen, 0, y, width - 1, y);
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
 * 1. When you need to generate a blank BMP canvas and add crisp, one‑pixel‑wide horizontal grid lines for a custom UI overlay.
 * 2. When creating printable forms or reports that require exact pixel alignment of separator lines in a BMP image.
 * 3. When programmatically drawing scan‑line patterns for testing image‑processing algorithms that expect BMP input.
 * 4. When building a simple barcode or ruler graphic where each row must be drawn as a solid black line on a white background.
 * 5. When automating the production of sprite sheets where horizontal lines define frame boundaries in a BMP file.
 */
