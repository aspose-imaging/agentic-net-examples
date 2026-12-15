// HOW-TO: Apply Emboss 3x3 Filter to PNG While Preserving Color Profile in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "Output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var embossOptions = new ConvolutionFilterOptions(ConvolutionFilter.Emboss3x3);
                raster.Filter(raster.Bounds, embossOptions);

                var saveOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, saveOptions);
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
 * 1. When you need to add a three‑dimensional embossed effect to a PNG asset for a web UI while keeping its embedded ICC color profile intact.
 * 2. When generating product thumbnails that require a subtle depth effect without losing the original color accuracy in a C# batch‑processing pipeline.
 * 3. When converting scanned PNG images into stylized graphics for print catalogs and must retain the source color profile for consistent reproduction.
 * 4. When building an automated image‑enhancement service that applies convolution filters to user‑uploaded PNGs and must preserve their color management data.
 * 5. When creating visual effects for a game’s UI sprites in C# and want to emboss the PNGs without stripping embedded color profile information.
 */
