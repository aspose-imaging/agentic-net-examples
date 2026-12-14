// HOW-TO: Add Text Watermark to BMP After SVG Rasterization in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputSvgPath = "input/sample.svg";
            string rasterBmpPath = "output/raster.bmp";
            string finalBmpPath = "output/final.bmp";

            if (!File.Exists(inputSvgPath))
            {
                Console.Error.WriteLine($"File not found: {inputSvgPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(rasterBmpPath));
            Directory.CreateDirectory(Path.GetDirectoryName(finalBmpPath));

            // Rasterize SVG to BMP
            using (Image svgImage = Image.Load(inputSvgPath))
            {
                BmpOptions bmpOptions = new BmpOptions();
                SvgRasterizationOptions svgRaster = new SvgRasterizationOptions
                {
                    PageWidth = svgImage.Width,
                    PageHeight = svgImage.Height
                };
                bmpOptions.VectorRasterizationOptions = svgRaster;
                svgImage.Save(rasterBmpPath, bmpOptions);
            }

            // Load BMP and add watermark text
            using (Image bmpImage = Image.Load(rasterBmpPath))
            {
                RasterImage raster = (RasterImage)bmpImage;
                Graphics graphics = new Graphics(raster);

                Font font = new Font("Arial", 36);
                using (SolidBrush brush = new SolidBrush(Color.Yellow))
                {
                    PointF location = new PointF(raster.Width - 200, raster.Height - 50);
                    graphics.DrawString("Sample Watermark", font, brush, location);
                }

                BmpOptions finalOptions = new BmpOptions();
                raster.Save(finalBmpPath, finalOptions);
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
 * 1. When you need to convert an SVG logo to a BMP file and embed a copyright notice directly onto the raster image in a .NET application.
 * 2. When generating printable BMP assets from vector graphics and want to overlay branding text before saving.
 * 3. When automating batch processing of SVG diagrams into BMP thumbnails with a visible watermark for security or identification.
 * 4. When creating BMP images for legacy systems that require raster format but also need a custom text overlay using Aspose.Imaging drawing API.
 * 5. When building a C# service that receives SVG files, rasterizes them to BMP, and adds a dynamic watermark for watermarked product images.
 */
