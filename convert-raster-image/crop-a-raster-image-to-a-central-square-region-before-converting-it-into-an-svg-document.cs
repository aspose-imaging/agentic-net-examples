// HOW-TO: Crop Image to Center Square and Convert to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.png";
            string outputPath = "Output\\result.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int width = image.Width;
                int height = image.Height;
                int side = Math.Min(width, height);
                int left = (width - side) / 2;
                int top = (height - side) / 2;

                Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(left, top, side, side);
                image.Crop(cropRect);

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = side,
                        PageHeight = side
                    };
                    image.Save(outputPath, svgOptions);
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
 * 1. When you need to generate a square SVG logo from a rectangular PNG avatar for responsive web design.
 * 2. When preparing product thumbnails, you can crop the central part of photos and export them as scalable SVG icons to keep file size low.
 * 3. When converting scanned documents to vector graphics, cropping to the page’s central area ensures the SVG focuses on the main content.
 * 4. When creating printable QR codes, you may crop a larger raster image to a perfect square before saving it as an SVG for crisp scaling.
 * 5. When building a C# image‑processing pipeline, you can use Aspose.Imaging to automatically center‑crop images and output them as SVG for use in UI components.
 */
