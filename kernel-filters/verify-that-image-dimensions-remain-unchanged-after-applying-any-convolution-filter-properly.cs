// HOW-TO: Verify Image Dimensions Remain Same After Gaussian Convolution Filter in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int originalWidth = image.Width;
                int originalHeight = image.Height;

                var kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetGaussian(3, 1.0);
                var options = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                image.Filter(image.Bounds, options);

                bool dimensionsUnchanged = image.Width == originalWidth && image.Height == originalHeight;
                Console.WriteLine($"Dimensions unchanged: {dimensionsUnchanged}");

                image.Save(outputPath);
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
 * 1. When you need to apply a Gaussian blur to a JPEG photo but must ensure the output image keeps the original width and height for layout consistency.
 * 2. When validating that a custom convolution filter in an Aspose.Imaging pipeline does not unintentionally resize images before further processing.
 * 3. When integrating image preprocessing in a C# web service that requires dimension‑preserving filters for thumbnails used in responsive design.
 * 4. When testing automated image‑enhancement scripts to confirm that applying any kernel, such as a 3×3 Gaussian, does not alter the raster dimensions.
 * 5. When debugging an image‑analysis workflow that relies on exact pixel coordinates, and you need to verify that filtering operations leave the image size unchanged.
 */
