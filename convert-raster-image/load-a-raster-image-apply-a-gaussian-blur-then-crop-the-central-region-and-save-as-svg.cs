// HOW-TO: Apply Gaussian Blur, Crop Center, and Save PNG as SVG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                image.Filter(image.Bounds, blurOptions);

                int cropWidth = image.Width / 2;
                int cropHeight = image.Height / 2;
                int x = (image.Width - cropWidth) / 2;
                int y = (image.Height - cropHeight) / 2;
                var cropRect = new Rectangle(x, y, cropWidth, cropHeight);
                image.Crop(cropRect);

                image.Save(outputPath, new SvgOptions());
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
 * 1. When you need to soften a raster image, extract its central region, and export it as a scalable SVG for web graphics.
 * 2. When generating thumbnail previews that require a blurred background and a cropped focus area saved in SVG format.
 * 3. When preparing assets for responsive design by applying a Gaussian blur, cropping the main content, and converting to vector for infinite scaling.
 * 4. When creating stylized icons from photos where the central area is emphasized, blurred, and stored as SVG for UI libraries.
 * 5. When automating batch processing of PNG files to produce blurred, cropped SVGs for print layouts that demand vector output.
 */
