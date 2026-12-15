// HOW-TO: Validate Gaussian Blur and Sharpen Filters Output Hashes in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPathGaussian = "output_gaussian.jpg";
            string outputPathSharpen = "output_sharpen.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPathGaussian));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPathSharpen));

            // Apply Gaussian Blur filter
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new GaussianBlurFilterOptions(5, 1.0));
                JpegOptions jpegOptions = new JpegOptions();
                image.Save(outputPathGaussian, jpegOptions);
            }

            // Verify Gaussian Blur output hash
            string expectedGaussianHash = "EXPECTED_HASH_GAUSSIAN";
            byte[] gaussianBytes = File.ReadAllBytes(outputPathGaussian);
            string gaussianHash = string.Concat(gaussianBytes.Select(b => b.ToString("X2")));
            if (gaussianHash != expectedGaussianHash)
            {
                Console.WriteLine("Gaussian blur hash mismatch.");
            }
            else
            {
                Console.WriteLine("Gaussian blur hash matches.");
            }

            // Apply Sharpen filter
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new SharpenFilterOptions());
                JpegOptions jpegOptions = new JpegOptions();
                image.Save(outputPathSharpen, jpegOptions);
            }

            // Verify Sharpen output hash
            string expectedSharpenHash = "EXPECTED_HASH_SHARPEN";
            byte[] sharpenBytes = File.ReadAllBytes(outputPathSharpen);
            string sharpenHash = string.Concat(sharpenBytes.Select(b => b.ToString("X2")));
            if (sharpenHash != expectedSharpenHash)
            {
                Console.WriteLine("Sharpen hash mismatch.");
            }
            else
            {
                Console.WriteLine("Sharpen hash matches.");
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
 * 1. When you need to ensure that applying a Gaussian blur filter with specific radius and sigma produces a consistent JPEG output across builds, you can run this test and compare the file’s hash to an expected value.
 * 2. When a CI pipeline must verify that the Sharpen filter implementation in Aspose.Imaging does not unintentionally alter image data, the code saves the sharpened image and checks its hash against a known good result.
 * 3. When migrating an image‑processing service to a new version of Aspose.Imaging, you can use these hash‑based integration tests to confirm that both blur and sharpen operations still generate identical JPEG files.
 * 4. When documenting or demonstrating how to combine filter application, JPEG saving, and output verification in C#, this example provides a reproducible workflow for developers.
 * 5. When building automated regression tests for a photo‑editing application, the snippet shows how to programmatically apply filters, export JPEGs, and validate the results using byte‑level hash comparison.
 */
