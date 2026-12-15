// HOW-TO: Check PNG File Size After Applying Emboss Filter in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.png";
            string outputPath = "Output\\embossed.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)img;

                double[,] customKernel = new double[,]
                {
                    { -2, -1,  0 },
                    { -1,  1,  1 },
                    {  0,  1,  2 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel);
                raster.Filter(raster.Bounds, filterOptions);

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                raster.Save(outputPath, pngOptions);
            }

            long originalSize = new FileInfo(inputPath).Length;
            long newSize = new FileInfo(outputPath).Length;

            if (newSize > originalSize * 1.5)
            {
                Console.WriteLine("Warning: The file size increased significantly after emboss filtering.");
            }
            else
            {
                Console.WriteLine("Emboss filtering completed. File size increase is within acceptable range.");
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
 * 1. When you need to apply an emboss effect to a PNG image in a .NET application while ensuring the output file does not become excessively large.
 * 2. When you want to compare the original and filtered PNG sizes to detect significant growth before storing or transmitting the image.
 * 3. When you are building an automated image‑processing pipeline that must maintain bandwidth limits by warning if a convolution filter inflates the PNG size beyond a threshold.
 * 4. When you need to programmatically save a filtered PNG using Aspose.Imaging with custom convolution kernels and verify size constraints.
 * 5. When you are debugging image‑filter performance and want to log a warning if an emboss operation increases the PNG file size by more than 50 %.
 */
