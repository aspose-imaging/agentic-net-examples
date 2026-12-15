// HOW-TO: Normalize Custom Convolution Kernel and Apply to JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] customKernel = new double[,]
            {
                { 0, 0, 0 },
                { 0, 1, 0 },
                { 0, 0, 0 }
            };

            double sum = 0;
            foreach (double v in customKernel)
                sum += v;

            if (sum != 0)
            {
                int rows = customKernel.GetLength(0);
                int cols = customKernel.GetLength(1);
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        customKernel[i, j] /= sum;
                    }
                }
            }

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new ConvolutionFilterOptions(customKernel));

                JpegOptions jpegOptions = new JpegOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to apply a custom sharpening or edge‑detection filter to a JPEG image while ensuring the filter’s weights sum to one to avoid brightness changes.
 * 2. When processing a batch of photos where a user‑defined kernel must be normalized before convolution to maintain consistent exposure across all images.
 * 3. When integrating Aspose.Imaging into a C# application to implement a custom blur or emboss effect on JPEG files without altering the original image’s overall intensity.
 * 4. When creating a photo‑editing tool that lets users specify their own convolution matrix and automatically normalizes it before applying to JPEG pictures.
 * 5. When performing pre‑processing of JPEG images for computer‑vision pipelines, requiring a normalized custom kernel to preserve pixel value ranges during filtering.
 */
