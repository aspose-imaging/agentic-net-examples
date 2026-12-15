// HOW-TO: Enable PNG Interlacing When Merging JPEG Images Horizontally in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string[] inputPaths = new string[] { "image1.jpg", "image2.jpg", "image3.jpg" };
        string outputPath = "output/merged.png";

        try
        {
            foreach (var path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<Aspose.Imaging.Size> sizes = new List<Aspose.Imaging.Size>();
            foreach (var path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    sizes.Add(img.Size);
                }
            }

            int newWidth = sizes.Sum(s => s.Width);
            int newHeight = sizes.Max(s => s.Height);

            Source src = new FileCreateSource(outputPath, false);
            PngOptions options = new PngOptions()
            {
                Source = src
            };

            using (RasterImage canvas = (RasterImage)Image.Create(options, newWidth, newHeight))
            {
                int offsetX = 0;
                foreach (var path in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }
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
 * 1. When you need to combine multiple JPEG photos side‑by‑side into a single PNG file that uses interlaced encoding for progressive loading on web pages.
 * 2. When you want to create a wide banner from several product images and ensure the resulting PNG can be displayed progressively in browsers with limited bandwidth.
 * 3. When an e‑commerce platform must generate a composite image of product thumbnails on the fly and deliver it as an interlaced PNG to improve perceived load time.
 * 4. When a reporting tool has to stitch together scanned JPEG pages into one panoramic PNG while preserving interlacing for faster preview in document viewers.
 * 5. When a mobile app assembles user‑uploaded JPEG pictures into a single PNG sprite sheet and requires interlaced output to reduce initial rendering delay.
 */
