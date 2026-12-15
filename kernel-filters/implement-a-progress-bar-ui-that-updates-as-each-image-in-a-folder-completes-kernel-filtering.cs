// HOW-TO: Apply Gaussian Blur to Folder Images with Progress Output in C# (Aspose.Imaging for .NET)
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
            string inputFolder = "input";
            string outputFolder = "output";

            Directory.CreateDirectory(outputFolder);

            string[] files = Directory.GetFiles(inputFolder);
            int total = files.Length;
            int processed = 0;

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = image as RasterImage;
                    if (raster == null)
                    {
                        Console.Error.WriteLine($"Skipping non-raster image: {inputPath}");
                        continue;
                    }

                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));

                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + "_filtered.jpg";
                    string outputPath = Path.Combine(outputFolder, outputFileName);

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var options = new JpegOptions();
                    raster.Save(outputPath, options);
                }

                processed++;
                Console.WriteLine($"Processed {processed}/{total} images.");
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
 * 1. When you need to batch‑process a collection of photos, applying a Gaussian blur filter to each file and saving the results as JPEGs.
 * 2. When you want to automatically create blurred versions of images for thumbnails or privacy masking in a .NET application.
 * 3. When you must monitor the processing status of thousands of raster images and display a simple console progress count.
 * 4. When you need to filter only raster images in a mixed‑format folder, skipping vector or unsupported files.
 * 5. When you require a quick way to generate blurred backups of original pictures while preserving the original filenames with a suffix.
 */
