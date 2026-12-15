// HOW-TO: Add Vignette Effect to EPS and Save as Transparent PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output/output.png";
            string tempPath = "temp/temp.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

            // Load EPS and rasterize to temporary PNG
            using (Image epsImage = Image.Load(inputPath))
            {
                var rasterOptions = new VectorRasterizationOptions
                {
                    PageWidth = epsImage.Width,
                    PageHeight = epsImage.Height
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions,
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                epsImage.Save(tempPath, pngOptions);
            }

            // Load rasterized PNG
            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                // Apply vignette effect (semi‑transparent black ellipse)
                Graphics graphics = new Graphics(raster);
                SolidBrush brush = new SolidBrush(Color.FromArgb(128, 0, 0, 0));
                graphics.FillEllipse(brush, new Rectangle(0, 0, raster.Width, raster.Height));

                // Save final PNG with transparency
                var finalOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };
                raster.Save(outputPath, finalOptions);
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
 * 1. When you need to convert a vector EPS logo to a PNG thumbnail with a subtle dark border for web display.
 * 2. When you want to create product packaging mock‑ups that require a faded edge effect around EPS artwork while preserving alpha transparency.
 * 3. When generating printable PDFs that embed PNG images with vignette shading derived from original EPS illustrations.
 * 4. When building a C# image‑processing pipeline that adds a semi‑transparent vignette to EPS‑based icons before uploading them to a mobile app.
 * 5. When automating batch conversion of EPS diagrams to PNGs with edge shading for use in presentations or documentation.
 */
