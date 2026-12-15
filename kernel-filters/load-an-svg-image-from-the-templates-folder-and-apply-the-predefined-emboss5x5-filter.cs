// HOW-TO: Apply Emboss5x5 Filter to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "templates/input.svg";
            string outputPath = "output/embossed.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            string tempPngPath = Path.Combine(Path.GetDirectoryName(outputPath), "temp.png");

            // Load SVG and rasterize to PNG
            using (Aspose.Imaging.Image svgImg = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.FileFormats.Svg.SvgImage svgImage = (Aspose.Imaging.FileFormats.Svg.SvgImage)svgImg;
                PngOptions pngOpts = new PngOptions();
                svgImage.Save(tempPngPath, pngOpts);
            }

            // Load raster image and apply emboss filter
            using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(tempPngPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)rasterImg;
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                    Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss5x5);
                var rect = new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height);
                raster.Filter(rect, filterOptions);

                PngOptions outOpts = new PngOptions();
                raster.Save(outputPath, outOpts);
            }

            // Cleanup temporary file
            if (File.Exists(tempPngPath))
            {
                File.Delete(tempPngPath);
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
 * 1. When you need to convert vector SVG logos into embossed PNG thumbnails for a web gallery.
 * 2. When you want to add a 3‑D embossed effect to SVG icons before embedding them in a Windows desktop application.
 * 3. When generating printable product labels that require a raised‑look effect on SVG artwork.
 * 4. When preprocessing SVG diagrams for machine‑learning models that expect raster images with enhanced edge contrast.
 * 5. When creating stylized UI assets where an emboss filter is applied to SVG illustrations for a modern visual style.
 */
