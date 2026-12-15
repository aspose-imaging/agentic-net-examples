// HOW-TO: Handle Invalid Convolution Kernel Exceptions When Converting SVG to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";
        string tempPath = "temp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
        Directory.CreateDirectory(Path.GetDirectoryName(tempPath) ?? ".");

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;
                PngOptions pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(tempPath, false)
                };
                svgImage.Save(tempPath, pngOptions);
            }

            using (Image tempImage = Image.Load(tempPath))
            {
                RasterImage rasterImage = (RasterImage)tempImage;

                double[,] kernel = new double[2, 3]
                {
                    { 0.0, 0.0, 0.0 },
                    { 0.0, 0.0, 0.0 }
                };

                try
                {
                    rasterImage.Filter(rasterImage.Bounds, new ConvolutionFilterOptions(kernel));
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error applying convolution filter: {ex.Message}");
                }

                PngOptions outOptions = new PngOptions();
                rasterImage.Save(outputPath, outOptions);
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
 * 1. When converting an SVG diagram to a PNG thumbnail and applying a custom convolution filter, you need to catch errors if the kernel dimensions are invalid.
 * 2. When building an automated image‑processing pipeline that rasterizes SVG assets, logging filter exceptions prevents the whole job from failing.
 * 3. When debugging a graphics application that uses Aspose.Imaging, capturing ConvolutionFilter errors helps identify mismatched kernel sizes before deployment.
 * 4. When creating a web service that accepts user‑defined kernels for SVG images, handling exceptions ensures the service returns a clear error message instead of a crash.
 * 5. When performing batch conversion of SVG files to PNG with custom sharpening or blurring, exception handling allows the process to continue even if some kernels are malformed.
 */
