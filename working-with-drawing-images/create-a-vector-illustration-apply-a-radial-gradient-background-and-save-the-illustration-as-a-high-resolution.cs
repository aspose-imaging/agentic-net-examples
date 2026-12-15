// HOW-TO: Create High Resolution TIFF with Radial Gradient Background in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/high_res.tiff";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 2000;
            int height = 2000;

            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
            tiffOptions.Compression = TiffCompressions.None;
            tiffOptions.Source = new FileCreateSource(outputPath, false);
            tiffOptions.ResolutionSettings = new ResolutionSetting(300, 300);

            using (TiffImage tiffImage = (TiffImage)Image.Create(tiffOptions, width, height))
            {
                RasterImage raster = (RasterImage)tiffImage;
                Color[] pixels = new Color[width * height];
                double cx = width / 2.0;
                double cy = height / 2.0;
                double maxDist = Math.Sqrt(cx * cx + cy * cy);

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        double dx = x - cx;
                        double dy = y - cy;
                        double dist = Math.Sqrt(dx * dx + dy * dy);
                        double t = dist / maxDist;
                        byte r = (byte)(255 * (1 - t));
                        byte g = (byte)(255 * (1 - t));
                        byte b = 255;
                        pixels[y * width + x] = Color.FromArgb(r, g, b);
                    }
                }

                raster.SavePixels(raster.Bounds, pixels);

                Graphics graphics = new Graphics(tiffImage);
                Pen pen = new Pen(Color.Red, 5);
                graphics.DrawEllipse(pen, new Rectangle(500, 500, 1000, 1000));

                using (SolidBrush brush = new SolidBrush(Color.Green))
                {
                    graphics.FillRectangle(brush, new Rectangle(750, 750, 500, 500));
                }

                tiffImage.Save();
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
 * 1. When a printing company needs to generate a 300 dpi TIFF file with a smooth radial gradient for large‑format posters using C#.
 * 2. When a medical imaging application must create a high‑resolution TIFF canvas and overlay vector shapes like ellipses for diagnostic overlays.
 * 3. When a GIS system requires a raster TIFF map background with a gradient sky effect before adding vector layers programmatically.
 * 4. When a digital artist wants to automate the production of background textures in TIFF format for game assets with precise resolution settings.
 * 5. When an archival tool needs to store vector illustrations as lossless TIFF files with custom gradients to preserve visual fidelity.
 */
