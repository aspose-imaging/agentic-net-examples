// HOW-TO: Apply Blur, Emboss, and Sharpen Filters to JPEG in C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.jpg";
                string outputPath = "output/output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = (RasterImage)image;

                    double[,] blurKernel = new double[,]
                    {
                        {0.04, 0.04, 0.04, 0.04, 0.04},
                        {0.04, 0.04, 0.04, 0.04, 0.04},
                        {0.04, 0.04, 0.04, 0.04, 0.04},
                        {0.04, 0.04, 0.04, 0.04, 0.04},
                        {0.04, 0.04, 0.04, 0.04, 0.04}
                    };
                    raster.Filter(raster.Bounds, new ConvolutionFilterOptions(blurKernel));

                    double[,] embossKernel = new double[,]
                    {
                        {-2, -1, 0},
                        {-1, 1, 1},
                        {0, 1, 2}
                    };
                    raster.Filter(raster.Bounds, new ConvolutionFilterOptions(embossKernel));

                    raster.Filter(raster.Bounds, new SharpenFilterOptions());

                    JpegOptions jpegOptions = new JpegOptions();
                    raster.Save(outputPath, jpegOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to add a soft blur, artistic emboss effect, and final sharpening to product photos before uploading them to an e‑commerce site, you can use this code with Aspose.Imaging for .NET.
 * 2. When preparing thumbnail previews for a gallery app that require a stylized look combining smoothing, edge‑highlighting, and crispness, the chained filters in C# automate the process on JPEG files.
 * 3. When a marketing team wants to batch‑process campaign images to create a consistent “soft‑edge then sharp” visual style, this snippet shows how to apply multiple convolution kernels and a sharpen filter in one pass.
 * 4. When building a desktop photo‑editing tool that lets users apply complex filter pipelines without external libraries, the example demonstrates how to chain a box blur, emboss, and sharpen using Aspose.Imaging’s RasterImage API.
 * 5. When generating print‑ready assets where the original JPEG needs subtle noise reduction followed by texture enhancement and final detail boost, the code provides a programmable solution in C#.
 */
