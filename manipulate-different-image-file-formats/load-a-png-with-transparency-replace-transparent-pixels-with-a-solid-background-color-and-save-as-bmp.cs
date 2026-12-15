// HOW-TO: Replace Transparent Pixels in PNG and Save as BMP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output/output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                if (!raster.IsCached) raster.CacheData();

                var bounds = new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height);
                int[] pixels = raster.LoadArgb32Pixels(bounds);

                Aspose.Imaging.Color bgColor = Aspose.Imaging.Color.FromArgb(255, 255, 255, 255);
                int bgArgb = (bgColor.A << 24) | (bgColor.R << 16) | (bgColor.G << 8) | bgColor.B;

                for (int i = 0; i < pixels.Length; i++)
                {
                    if ((pixels[i] >> 24) == 0)
                    {
                        pixels[i] = bgArgb;
                    }
                }

                raster.SaveArgb32Pixels(bounds, pixels);

                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.Source = new FileCreateSource(outputPath, false);
                raster.Save(outputPath, bmpOptions);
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
 * 1. When you need to embed a PNG logo with transparent areas into a legacy Windows application that only accepts BMP images.
 * 2. When preparing images for printing on devices that cannot handle alpha channels, you replace the transparent pixels with a solid background color before saving as BMP.
 * 3. When converting game assets to BMP textures for an engine that does not support PNG transparency, ensuring all transparent regions become opaque.
 * 4. When generating report thumbnails where transparent PNGs must appear with a uniform background, you convert them to BMP with the desired fill color.
 * 5. When batch‑processing user‑uploaded PNG files to guarantee compatibility with older operating systems that only read BMP format.
 */
