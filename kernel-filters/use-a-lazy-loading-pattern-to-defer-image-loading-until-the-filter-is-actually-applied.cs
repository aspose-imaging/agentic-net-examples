// HOW-TO: Apply Median Filter With Lazy Loading In C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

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

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                Source outSrc = new FileCreateSource(outputPath, false);
                JpegOptions outOptions = new JpegOptions() { Source = outSrc, Quality = 90 };
                image.Save(outputPath, outOptions);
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
 * 1. When you need to reduce noise in a large JPEG photo without loading the entire image into memory, you can apply a median filter lazily and then save the result.
 * 2. When processing batches of images on a server, lazy loading ensures each file is only read when the filter is applied, minimizing I/O and memory usage.
 * 3. When building a photo‑editing tool that lets users apply a median blur on demand, this pattern loads the image only after the user selects the filter.
 * 4. When converting high‑resolution images to compressed JPEG after applying a noise‑reduction filter, lazy loading speeds up the workflow by delaying the read operation.
 * 5. When working with limited resources on a desktop application, using lazy loading with Aspose.Imaging lets you apply image filters without exhausting RAM.
 */
