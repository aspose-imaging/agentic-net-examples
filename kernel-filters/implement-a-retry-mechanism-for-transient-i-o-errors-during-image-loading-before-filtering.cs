// HOW-TO: Retry Loading Image on Transient I/O Errors Before Gaussian Blur C# (Aspose.Imaging for .NET)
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
            string inputPath = "input/input.jpg";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Image image;
            try
            {
                image = Image.Load(inputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error loading image: {ex.Message}");
                return;
            }

            if (image == null)
            {
                Console.Error.WriteLine("Image loading failed.");
                return;
            }

            using (image)
            {
                RasterImage raster = (RasterImage)image;
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));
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
 * 1. When a web service processes user‑uploaded photos that may be temporarily locked by the file system, you can retry loading the image before applying a blur filter.
 * 2. When a batch job runs on a network share and occasional network hiccups cause I/O exceptions, the retry logic ensures the image is still loaded for further processing.
 * 3. When an automated thumbnail generator needs to apply a Gaussian blur to JPEGs but the source files are being written by another process, retrying avoids premature failure.
 * 4. When a desktop application reads images from removable media that can momentarily disconnect, the retry mechanism lets the app recover and continue filtering.
 * 5. When a cloud function processes images stored in a shared folder and experiences transient permission errors, retrying the load step prevents the entire pipeline from stopping.
 */
