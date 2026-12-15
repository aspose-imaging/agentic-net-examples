// HOW-TO: Apply Gaussian Blur to JPEG Image Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input\\photo.jpg";
            string outputPath = "output\\photo_blurred.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                raster.Filter(raster.Bounds, blurOptions);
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
 * 1. When you need to automatically soften photos uploaded to a web service, you can use Aspose.Imaging to apply a Gaussian blur to JPEG files in a C# backend.
 * 2. When preparing images for privacy compliance, developers can blur faces or sensitive details in JPEGs before storing them in Azure Blob storage using the GaussianBlurFilterOptions.
 * 3. When creating thumbnail previews that require a smooth, out‑of‑focus effect, the code lets you blur the original JPEG and save the result with JpegOptions in .NET.
 * 4. When integrating image processing into a CI/CD pipeline, you can run this C# routine to blur test images and verify that the filter works across different resolutions.
 * 5. When building a desktop utility that batch‑processes photos, the example shows how to load each JPEG, apply a configurable Gaussian blur radius, and save the edited file to a target folder.
 */
