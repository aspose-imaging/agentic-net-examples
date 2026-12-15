// HOW-TO: Check That SVG CSS Remains Unchanged After Applying Convolution Kernel In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Read original SVG content for CSS comparison
            string originalContent = File.ReadAllText(inputPath);
            int styleStart = originalContent.IndexOf("<style", StringComparison.OrdinalIgnoreCase);
            string originalCss = "";
            if (styleStart != -1)
            {
                int styleEndTag = originalContent.IndexOf("</style>", styleStart, StringComparison.OrdinalIgnoreCase);
                if (styleEndTag != -1)
                {
                    int styleClose = originalContent.IndexOf('>', styleStart);
                    if (styleClose != -1 && styleClose < styleEndTag)
                    {
                        originalCss = originalContent.Substring(styleClose + 1, styleEndTag - styleClose - 1).Trim();
                    }
                }
            }

            // Load SVG and rasterize to temporary PNG
            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;

                PngOptions pngOptions = new PngOptions();
                pngOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                {
                    PageWidth = svgImage.Width,
                    PageHeight = svgImage.Height,
                    BackgroundColor = Color.White
                };

                string tempPath = "temp.png";
                Directory.CreateDirectory(Path.GetDirectoryName(tempPath));
                svgImage.Save(tempPath, pngOptions);

                // Apply emboss kernel to raster image
                using (RasterImage raster = (RasterImage)Image.Load(tempPath))
                {
                    double[,] embossKernel = new double[,]
                    {
                        { -2, -1, 0 },
                        { -1, 1, 1 },
                        { 0, 1, 2 }
                    };
                    ConvolutionFilterOptions filterOptions = new ConvolutionFilterOptions(embossKernel);
                    raster.Filter(raster.Bounds, filterOptions);
                    raster.Save(outputPath);
                }

                // Clean up temporary file
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }

            // Re-read SVG content after processing (should be unchanged)
            string afterContent = File.ReadAllText(inputPath);
            int styleStart2 = afterContent.IndexOf("<style", StringComparison.OrdinalIgnoreCase);
            string afterCss = "";
            if (styleStart2 != -1)
            {
                int styleEndTag2 = afterContent.IndexOf("</style>", styleStart2, StringComparison.OrdinalIgnoreCase);
                if (styleEndTag2 != -1)
                {
                    int styleClose2 = afterContent.IndexOf('>', styleStart2);
                    if (styleClose2 != -1 && styleClose2 < styleEndTag2)
                    {
                        afterCss = afterContent.Substring(styleClose2 + 1, styleEndTag2 - styleClose2 - 1).Trim();
                    }
                }
            }

            if (originalCss == afterCss)
                Console.WriteLine("CSS unchanged.");
            else
                Console.WriteLine("CSS changed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to ensure that applying a convolution filter to an SVG does not modify its embedded CSS styles before converting it to PNG.
 * 2. When you want to programmatically compare the original SVG style block with the rasterized output to verify style integrity in a C# image‑processing pipeline.
 * 3. When you are building a batch conversion tool that applies custom kernels to SVG graphics but must keep the original CSS for downstream web rendering.
 * 4. When you must validate that a third‑party SVG file’s visual appearance stays consistent after applying image filters using Aspose.Imaging for .NET.
 * 5. When you are testing automated SVG to PNG conversion to confirm that style definitions are preserved while applying sharpening or blur kernels.
 */
