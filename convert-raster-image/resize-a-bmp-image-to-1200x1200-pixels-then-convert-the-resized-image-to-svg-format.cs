// HOW-TO: Resize BMP to 1200x1200 and Convert to SVG in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.bmp";
        string outputPath = "output/output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.Resize(1200, 1200);
                var svgOptions = new SvgOptions();
                raster.Save(outputPath, svgOptions);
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
 * 1. When you need to generate a scalable vector version of a legacy BMP logo for responsive web design, you can resize it to a fixed 1200 × 1200 pixel canvas and save it as SVG using C#.
 * 2. When an automated batch process must prepare high‑resolution thumbnails from BMP files before converting them to SVG for inclusion in PDF reports, this code provides the required resizing and format conversion.
 * 3. When a desktop application imports user‑provided BMP drawings and must output them as SVG graphics that scale without loss of quality, the snippet resizes the raster image and performs the conversion in .NET.
 * 4. When migrating an old asset library of BMP icons to a modern vector‑based UI, you can programmatically resize each icon to a uniform size and convert it to SVG for use in XAML or HTML.
 * 5. When a server‑side service receives BMP images from IoT devices and needs to store them as lightweight, resolution‑independent SVG files after normalizing them to 1200 × 1200 pixels, this example shows how to do it with Aspose.Imaging.
 */
