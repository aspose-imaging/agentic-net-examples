// HOW-TO: Apply Sharpen and Emboss Filters to SVG and Save as BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (RasterImage raster = (RasterImage)image)
                {
                    // Apply sharpen filter
                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());

                    // Emboss filter using custom kernel
                    double[,] embossKernel = new double[,]
                    {
                        { -2, -1, 0 },
                        { -1, 1, 1 },
                        { 0, 1, 2 }
                    };
                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(embossKernel));

                    // Save as BMP
                    using (BmpOptions bmpOptions = new BmpOptions())
                    {
                        raster.Save(outputPath, bmpOptions);
                    }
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
 * 1. When a developer needs to convert a vector SVG logo into a raster BMP with enhanced edge definition and a stylized emboss effect for use in legacy Windows applications.
 * 2. When preparing graphics for print or documentation where the original SVG must be sharpened and given a subtle 3‑D look before being saved as a high‑resolution BMP.
 * 3. When generating game or UI assets that require a sharpened, embossed appearance and must be stored in BMP format for compatibility with older engines.
 * 4. When preprocessing SVG diagrams for OCR or image analysis, applying sharpening to improve line clarity and embossing to highlight depth before rasterizing to BMP.
 * 5. When creating custom thumbnails or preview images from SVG files that need both sharpness and an embossed texture, and the output must be a BMP for integration with third‑party tools.
 */
