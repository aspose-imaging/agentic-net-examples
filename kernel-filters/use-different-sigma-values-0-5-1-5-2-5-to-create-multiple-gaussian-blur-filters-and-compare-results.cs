// HOW-TO: Apply Multiple Gaussian Blur Filters with Different Sigma Values in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);

            double[] sigmaValues = { 0.5, 1.5, 2.5 };
            int radius = 5;

            foreach (double sigma in sigmaValues)
            {
                string sigmaString = sigma.ToString().Replace('.', '_');
                string outputPath = Path.Combine(outputDirectory, $"blur_sigma_{sigmaString}.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
                {
                    Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                    var options = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(radius, sigma);
                    raster.Filter(raster.Bounds, options);

                    JpegOptions jpegOptions = new JpegOptions();
                    raster.Save(outputPath, jpegOptions);
                }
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
 * 1. When you need to generate preview thumbnails with varying blur strengths to evaluate visual impact for a photo‑editing UI.
 * 2. When you want to batch‑process a single image into several JPEG files, each using a different Gaussian sigma for quality‑control testing.
 * 3. When you are comparing the effect of different blur radii on a JPEG image to choose the optimal setting for background defocus in a web app.
 * 4. When you need to create side‑by‑side samples of low, medium, and high Gaussian blur for documentation or marketing materials.
 * 5. When you are automating image preprocessing for a machine‑learning pipeline and must experiment with multiple sigma values to find the best noise‑reduction level.
 */
