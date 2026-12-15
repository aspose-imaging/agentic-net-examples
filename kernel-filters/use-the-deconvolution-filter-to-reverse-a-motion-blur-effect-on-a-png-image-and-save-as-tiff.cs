// HOW-TO: Remove Motion Blur from PNG and Save as TIFF Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\image.png";
        string outputPath = "Output\\result.tiff";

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
                RasterImage raster = (RasterImage)image;

                double[,] motionKernel = ConvolutionFilter.GetBlurMotion(5, 45);
                var deconvOptions = new DeconvolutionFilterOptions(motionKernel);
                raster.Filter(raster.Bounds, deconvOptions);
                raster.Save(outputPath, new TiffOptions(TiffExpectedFormat.Default));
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
 * 1. When you need to restore a blurred PNG captured by a moving camera and output a high‑quality TIFF for printing.
 * 2. When processing scanned documents that suffered motion blur and you must convert them to TIFF for archival.
 * 3. When building an automated image‑enhancement pipeline that deblurs PNG assets before storing them in a lossless TIFF format.
 * 4. When a web service receives PNG uploads with motion blur and you need to correct them and return TIFF files for downstream analysis.
 * 5. When integrating Aspose.Imaging into a C# application to clean up motion‑blurred PNG screenshots and preserve the result as a TIFF for further editing.
 */
