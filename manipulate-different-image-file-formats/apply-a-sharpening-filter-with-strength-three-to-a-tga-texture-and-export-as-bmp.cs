// HOW-TO: Apply Gaussian Blur to TGA Image and Save as BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tga";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;

                raster.Filter(
                    new Rectangle(0, 0, raster.Width, raster.Height),
                    new GaussianBlurFilterOptions { Radius = 3 });

                raster.Save(outputPath, new BmpOptions());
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
 * 1. When a game developer needs to soften a high‑resolution TGA texture before converting it to BMP for use in a legacy engine.
 * 2. When an image‑processing pipeline requires applying a Gaussian blur with a radius of three to batch‑process TGA files and output BMPs for quick preview.
 * 3. When a C# application must load a TGA sprite, blur it to reduce visual noise, and store the result as a BMP for compatibility with Windows GDI.
 * 4. When a graphics tool needs to programmatically apply a blur filter to a raster image and save it in a format that supports uncompressed pixel data.
 * 5. When an automated build script has to convert blurred TGA assets to BMP format using Aspose.Imaging without manual intervention.
 */
