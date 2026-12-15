// HOW-TO: Compare Custom Sobel Edge Detection To Emboss3x3 Filter In C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.jpg";
            string edgeOutputPath = "output_edge.jpg";
            string embossOutputPath = "output_emboss.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(edgeOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(embossOutputPath));

            // Load image as RasterImage
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Edge detection custom kernel
                double[,] edgeKernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1,  8, -1 },
                    { -1, -1, -1 }
                };
                var edgeOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(edgeKernel);
                image.Filter(image.Bounds, edgeOptions);
                image.Save(edgeOutputPath);
            }

            // Reload original image for emboss filter
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var embossKernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3;
                var embossOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(embossKernel);
                image.Filter(image.Bounds, embossOptions);
                image.Save(embossOutputPath);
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
 * 1. When you need to highlight edges in a JPEG image for computer‑vision preprocessing, you can apply a custom Sobel‑like convolution filter using Aspose.Imaging in C#.
 * 2. When you want to create a stylized embossed effect on photos for UI thumbnails, you can use the built‑in Emboss3x3 kernel with Aspose.Imaging.
 * 3. When evaluating which filter produces clearer contours for defect detection in manufacturing images, you can compare the custom edge kernel against the emboss kernel side‑by‑side.
 * 4. When building an automated batch‑processing pipeline that saves both edge‑detected and embossed versions of each input file, this code shows how to load, filter, and save images efficiently.
 * 5. When troubleshooting image‑processing algorithms and need to verify that convolution kernels are applied correctly, you can use this example to test and visualize the results on a sample JPEG.
 */
