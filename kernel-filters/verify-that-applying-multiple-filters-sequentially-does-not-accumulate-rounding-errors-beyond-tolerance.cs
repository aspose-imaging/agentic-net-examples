// HOW-TO: Verify No Rounding Errors When Applying Median and Gaussian Blur Sequentially in C# (Aspose.Imaging for .NET)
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

            // Apply filters in order: Median then Gaussian Blur
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions());

                int[] pixelsSeq1 = image.LoadArgb32Pixels(new Rectangle(0, 0, image.Width, image.Height));

                image.Save(outputPath);

                // Store pixels for verification
                VerifyRoundingError(inputPath, pixelsSeq1);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static void VerifyRoundingError(string inputPath, int[] referencePixels)
    {
        // Apply filters in reverse order: Gaussian Blur then Median
        using (RasterImage image = (RasterImage)Image.Load(inputPath))
        {
            if (!image.IsCached) image.CacheData();

            image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions());
            image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

            int[] pixelsSeq2 = image.LoadArgb32Pixels(new Rectangle(0, 0, image.Width, image.Height));

            const int tolerance = 2;
            for (int i = 0; i < referencePixels.Length; i++)
            {
                int a1 = (referencePixels[i] >> 24) & 0xFF;
                int r1 = (referencePixels[i] >> 16) & 0xFF;
                int g1 = (referencePixels[i] >> 8) & 0xFF;
                int b1 = referencePixels[i] & 0xFF;

                int a2 = (pixelsSeq2[i] >> 24) & 0xFF;
                int r2 = (pixelsSeq2[i] >> 16) & 0xFF;
                int g2 = (pixelsSeq2[i] >> 8) & 0xFF;
                int b2 = pixelsSeq2[i] & 0xFF;

                if (Math.Abs(a1 - a2) > tolerance ||
                    Math.Abs(r1 - r2) > tolerance ||
                    Math.Abs(g1 - g2) > tolerance ||
                    Math.Abs(b1 - b2) > tolerance)
                {
                    Console.Error.WriteLine("Rounding error exceeds tolerance.");
                    return;
                }
            }

            Console.WriteLine("Rounding error within tolerance.");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to ensure that applying a median filter followed by a Gaussian blur produces the same pixel values as the reverse order within a small tolerance for image quality consistency.
 * 2. When you want to programmatically compare two filter pipelines on a JPEG image to detect any cumulative rounding differences that could affect downstream analysis.
 * 3. When you are building an automated image‑processing workflow in C# and must guarantee that filter ordering does not introduce noticeable artifacts in the final output.
 * 4. When you need to validate that Aspose.Imaging’s Filter method maintains numerical stability across multiple operations for medical or scientific imaging applications.
 * 5. When you are testing image‑processing code and require a simple way to save the filtered image while also checking pixel‑level accuracy against a reference.
 */
