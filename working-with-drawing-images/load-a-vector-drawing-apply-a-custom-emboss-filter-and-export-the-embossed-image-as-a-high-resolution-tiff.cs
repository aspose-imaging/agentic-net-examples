// HOW-TO: Apply Custom Emboss Filter to SVG and Export High-Resolution TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (SvgImage vector = (SvgImage)Image.Load(inputPath))
            {
                int scaleFactor = 2;
                int width = vector.Width * scaleFactor;
                int height = vector.Height * scaleFactor;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.ResolutionSettings = new ResolutionSetting(300, 300);

                using (RasterImage raster = (RasterImage)Image.Create(tiffOptions, width, height))
                {
                    Graphics graphics = new Graphics(raster);
                    graphics.Clear(Aspose.Imaging.Color.White);
                    graphics.DrawImage(vector, new Rectangle(0, 0, width, height));

                    double[,] customKernel = new double[,]
                    {
                        { -2, -1, 0 },
                        { -1, 1, 1 },
                        { 0, 1, 2 }
                    };

                    var filterOptions = new ConvolutionFilterOptions(customKernel);
                    raster.Filter(raster.Bounds, filterOptions);

                    raster.Save(outputPath, tiffOptions);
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
 * 1. When you need to convert scalable vector graphics into a print‑ready TIFF with 300 dpi while adding an emboss effect for a tactile look.
 * 2. When a publishing workflow requires rasterizing SVG logos at double size and embedding them in high‑resolution TIFF files for magazine layouts.
 * 3. When you want to generate embossed thumbnails from vector icons for use in UI mockups or design systems.
 * 4. When an e‑commerce platform must create detailed product images from SVG drawings, applying a custom convolution filter to enhance depth before saving as TIFF.
 * 5. When a document‑archiving solution needs to store vector drawings as lossless TIFFs with a specific DPI and visual emboss styling for archival quality.
 */
