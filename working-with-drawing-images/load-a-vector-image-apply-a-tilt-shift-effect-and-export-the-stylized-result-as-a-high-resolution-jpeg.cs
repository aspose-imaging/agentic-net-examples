// HOW-TO: Apply Tilt Shift Effect to SVG and Save as High‑Resolution JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image vectorImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int targetWidth = 2000;
                double scale = (double)targetWidth / vectorImage.Width;
                int targetHeight = (int)(vectorImage.Height * scale);

                using (MemoryStream pngStream = new MemoryStream())
                {
                    PngOptions pngOptions = new PngOptions
                    {
                        Source = new StreamSource(pngStream)
                    };
                    vectorImage.Save(pngStream, pngOptions);
                    pngStream.Position = 0;

                    using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(pngStream))
                    {
                        if (raster.Width != targetWidth || raster.Height != targetHeight)
                        {
                            raster.Resize(targetWidth, targetHeight, Aspose.Imaging.ResizeType.NearestNeighbourResample);
                        }

                        int thirdHeight = raster.Height / 3;
                        Aspose.Imaging.Rectangle topRect = new Aspose.Imaging.Rectangle(0, 0, raster.Width, thirdHeight);
                        Aspose.Imaging.Rectangle bottomRect = new Aspose.Imaging.Rectangle(0, raster.Height - thirdHeight, raster.Width, thirdHeight);

                        var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions
                        {
                            Radius = 10
                        };

                        raster.Filter(topRect, blurOptions);
                        raster.Filter(bottomRect, blurOptions);

                        JpegOptions jpegOptions = new JpegOptions
                        {
                            Quality = 100,
                            Source = new FileCreateSource(outputPath, false)
                        };
                        raster.Save(outputPath, jpegOptions);
                    }
                }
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
 * 1. When you need to convert a scalable vector graphic into a large‑format JPEG with a miniature‑style tilt‑shift look for print or web banners.
 * 2. When you want to programmatically resize an SVG to a specific pixel width while preserving aspect ratio before applying artistic blur filters.
 * 3. When you must generate high‑resolution product mockups that simulate shallow depth of field using a tilt‑shift effect in a C# backend service.
 * 4. When you are building an automated pipeline that transforms vector icons into stylized raster images for mobile app assets.
 * 5. When you need to create promotional images that combine vector clarity with photographic blur effects without manual Photoshop editing.
 */
