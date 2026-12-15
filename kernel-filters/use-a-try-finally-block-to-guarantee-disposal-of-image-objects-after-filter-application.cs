// HOW-TO: Apply Median Filter to JPEG and Save with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3);
                raster.Filter(new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height), filterOptions);
                var saveOptions = new JpegOptions();
                image.Save(outputPath, saveOptions);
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
 * 1. When you need to reduce noise in a JPEG photo before further analysis, you can apply a median filter using Aspose.Imaging in C#.
 * 2. When processing scanned documents that contain speckles, the code can clean the image and save the result as a new JPEG.
 * 3. When building an automated image‑processing pipeline that must ensure resources are released even on errors, the try‑catch with disposal pattern guarantees proper cleanup.
 * 4. When converting raw image files to a web‑friendly JPEG after applying a smoothing filter, this approach handles loading, filtering, and saving in one step.
 * 5. When integrating image enhancement into a desktop application that validates file existence and creates output directories automatically, this snippet provides a ready‑to‑use solution.
 */
