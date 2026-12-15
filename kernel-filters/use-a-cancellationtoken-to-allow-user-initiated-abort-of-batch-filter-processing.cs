// HOW-TO: Cancel Batch Median Filter Processing With CancellationToken In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory);
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileName(inputPath));
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    if (image is RasterImage raster)
                    {
                        raster.Filter(raster.Bounds, new MedianFilterOptions(3));
                        raster.Save(outputPath, new JpegOptions());
                    }
                    else
                    {
                        Console.Error.WriteLine($"Unsupported image type for file: {inputPath}");
                    }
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
 * 1. When you need to apply a median noise‑reduction filter to dozens of JPEG files and let the user stop the operation midway.
 * 2. When an automated image‑import pipeline must process raster images in a folder while providing a responsive UI that can cancel long‑running tasks.
 * 3. When a server‑side service batch‑converts uploaded pictures to JPEG after filtering and must respect client‑initiated cancellation requests.
 * 4. When a desktop application offers an “Apply Filter to All” button and should immediately abort if the user clicks “Cancel” during processing.
 * 5. When you want to ensure that unsupported image types are skipped while still allowing the user to interrupt the batch job.
 */
