// HOW-TO: Apply Gaussian Blur to JPEG Using Env Variables for Sigma and Size in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            string sigmaEnv = Environment.GetEnvironmentVariable("GAUSSIAN_SIGMA");
            string sizeEnv = Environment.GetEnvironmentVariable("GAUSSIAN_SIZE");

            double sigma = 1.0;
            int size = 3;

            if (!string.IsNullOrEmpty(sigmaEnv) && double.TryParse(sigmaEnv, out double sigmaParsed))
            {
                sigma = sigmaParsed;
            }

            if (!string.IsNullOrEmpty(sizeEnv) && int.TryParse(sizeEnv, out int sizeParsed))
            {
                size = sizeParsed;
            }

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(size, sigma);
                raster.Filter(raster.Bounds, filterOptions);
                raster.Save(outputPath, new JpegOptions());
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
 * 1. When you need to blur a JPEG image in a CI/CD pipeline and want the blur intensity to be controlled by environment variables without changing code.
 * 2. When deploying an image‑processing microservice that must adapt its Gaussian blur radius and sigma based on configuration per environment (dev, test, prod).
 * 3. When processing user‑uploaded photos on a web server and you want to apply a consistent blur while allowing ops to tweak the strength via environment settings.
 * 4. When building a batch script that runs on different machines and the blur parameters need to be set per machine using system environment variables.
 * 5. When creating automated tests for image filters where the expected blur effect can be varied by setting GAUSSIAN_SIGMA and GAUSSIAN_SIZE without recompiling.
 */
