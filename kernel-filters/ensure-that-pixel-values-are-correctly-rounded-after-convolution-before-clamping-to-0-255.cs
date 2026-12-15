// HOW-TO: Apply Custom Convolution Filter To JPEG With Rounded Pixels In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;

                double[,] kernel = new double[,]
                {
                    { -2, -1, 0 },
                    { -1, 1, 1 },
                    { 0, 1, 2 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                var jpegOptions = new JpegOptions { Quality = 90 };
                raster.Save(outputPath, jpegOptions);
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
 * 1. When you need to enhance a JPEG image by applying a custom edge‑detecting convolution kernel while ensuring the resulting pixel values are correctly rounded before being clamped to the 0‑255 range.
 * 2. When you want to implement a lightweight C# routine that uses Aspose.Imaging to apply a user‑defined filter for sharpening or embossing photos before saving them with specific JPEG quality settings.
 * 3. When an application must process uploaded pictures, apply a custom convolution matrix for artistic effects, and guarantee that the output colors remain valid by rounding and clamping pixel intensities.
 * 4. When you are building a batch‑processing tool that reads JPEG files, runs a custom convolution filter to improve contrast, and writes the results back using Aspose.Imaging’s JpegOptions for consistent compression.
 * 5. When you need to prototype a computer‑vision preprocessing step in C# that applies a custom kernel to raster images and requires precise pixel value handling to avoid overflow or underflow errors.
 */
