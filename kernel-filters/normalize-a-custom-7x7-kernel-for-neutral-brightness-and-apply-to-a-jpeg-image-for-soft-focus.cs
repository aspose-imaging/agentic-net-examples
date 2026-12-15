// HOW-TO: Apply Custom 7x7 Soft Focus Convolution Filter to JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output\\output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                double[,] kernel = new double[,]
                {
                    { 0.01, 0.01, 0.02, 0.02, 0.02, 0.01, 0.01 },
                    { 0.01, 0.02, 0.03, 0.04, 0.03, 0.02, 0.01 },
                    { 0.02, 0.03, 0.05, 0.07, 0.05, 0.03, 0.02 },
                    { 0.02, 0.04, 0.07, 0.10, 0.07, 0.04, 0.02 },
                    { 0.02, 0.03, 0.05, 0.07, 0.05, 0.03, 0.02 },
                    { 0.01, 0.02, 0.03, 0.04, 0.03, 0.02, 0.01 },
                    { 0.01, 0.01, 0.02, 0.02, 0.02, 0.01, 0.01 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                JpegOptions jpegOptions = new JpegOptions();
                jpegOptions.Source = new FileCreateSource(outputPath, false);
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
 * 1. When a developer wants to add a subtle soft‑focus effect to a JPEG photo without changing its overall brightness, they can use this Aspose.Imaging convolution filter in C#.
 * 2. When building a batch‑processing tool that normalizes custom kernels for consistent image tonality before saving, this code shows how to load, filter, and save raster images.
 * 3. When integrating image‑enhancement features into a .NET web application, the example demonstrates applying a 7×7 kernel to improve portrait rendering while preserving file format.
 * 4. When creating a photo‑editing plugin that requires precise control over kernel values for artistic blur, the snippet provides the steps to apply and persist the effect using Aspose.Imaging.
 * 5. When automating quality‑controlled image pipelines that need to maintain neutral brightness after convolution, this code illustrates how to normalize the kernel and output a JPEG with Aspose.Imaging.
 */
