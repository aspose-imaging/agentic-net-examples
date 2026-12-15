// HOW-TO: Convert JPEG2000 to JPEG with Color Inversion and 85% Quality in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
            string inputPath = Path.Combine("Input", "image.jp2");
            string outputPath = Path.Combine("Output", "image.jpg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img = Image.Load(inputPath, new LoadOptions { BufferSizeHint = 1 }))
            {
                RasterImage raster = img as RasterImage;
                if (raster != null)
                {
                    if (!raster.IsCached) raster.CacheData();

                    int width = raster.Width;
                    int height = raster.Height;
                    var rect = new Rectangle(0, 0, width, height);
                    int[] pixels = raster.LoadArgb32Pixels(rect);
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        int p = pixels[i];
                        int a = (p >> 24) & 0xFF;
                        int r = (p >> 16) & 0xFF;
                        int g = (p >> 8) & 0xFF;
                        int b = p & 0xFF;
                        r = 255 - r;
                        g = 255 - g;
                        b = 255 - b;
                        pixels[i] = (a << 24) | (r << 16) | (g << 8) | b;
                    }
                    raster.SaveArgb32Pixels(rect, pixels);
                }

                JpegOptions jpegOptions = new JpegOptions
                {
                    Quality = 85,
                    Source = new FileCreateSource(outputPath, false)
                };
                img.Save(outputPath, jpegOptions);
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
 * 1. When you need to read a large JPEG2000 file in a memory‑constrained .NET application, invert its colors, and output a smaller JPEG for web display.
 * 2. When a medical imaging system stores scans as JPEG2000 and you must generate preview thumbnails with reversed colors at a specific JPEG quality setting.
 * 3. When an e‑commerce platform receives high‑resolution JPEG2000 product images and requires on‑the‑fly color correction before saving them as compressed JPEGs for faster page loads.
 * 4. When a batch‑processing service must load JPEG2000 images using a 1 MB buffer hint, manipulate ARGB pixel data, and archive the results as JPEGs with 85 % quality.
 * 5. When a desktop utility needs to convert archival JPEG2000 photos to standard JPEG format while applying a simple negative effect and controlling output file size via quality parameter.
 */
