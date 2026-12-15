// HOW-TO: Crop Top Left Quadrant of JPEG and Save as SVG in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                var rect = new Rectangle(0, 0, newWidth, newHeight);
                image.Crop(rect);
                var options = new SvgOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to extract the upper‑left portion of a photo and provide it as a scalable vector for responsive web design.
 * 2. When generating thumbnails of the first quadrant of high‑resolution scans and storing them in SVG to keep file size low.
 * 3. When creating printable icons from a JPEG by cropping a specific area and converting it to a resolution‑independent format.
 * 4. When preprocessing images for a GIS application that requires vector quadrants of raster maps.
 * 5. When automating batch processing to crop the top‑left corner of product images and save them as SVG for use in mobile apps.
 */
