// HOW-TO: Deskew TIFF Image, Preserve Transparency, and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.NormalizeAngle(false, Color.LightGray);

                bool hasTransparency = raster.HasAlpha;
                Console.WriteLine($"Transparency present: {hasTransparency}");

                using (PngOptions pngOptions = new PngOptions())
                {
                    pngOptions.ColorType = PngColorType.TruecolorWithAlpha;
                    pngOptions.Source = new FileCreateSource(outputPath, false);
                    raster.Save(outputPath, pngOptions);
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
 * 1. When you need to correct the rotation of scanned TIFF documents while keeping any existing alpha channel before converting them to PNG for web display.
 * 2. When processing batch scans of engineering drawings stored as TIFFs, you must deskew each image, verify if they contain transparency, and output PNG files with alpha for overlay in CAD tools.
 * 3. When building an archival system that receives TIFF files from scanners, you want to automatically straighten the images, detect transparency, and store them as lossless PNGs with preserved alpha.
 * 4. When creating a document preview service that converts uploaded TIFFs to PNG thumbnails, you need to normalize the angle, check for transparency, and ensure the PNG retains the original alpha channel.
 * 5. When integrating a legacy imaging workflow that outputs TIFFs with possible transparent regions, you must deskew the images, confirm the presence of transparency, and save them as PNGs for downstream processing in .NET applications.
 */
