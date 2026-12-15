// HOW-TO: Measure Magic Wand Mask Generation Time on Different Image Resolutions in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new string[]
            {
                "Images\\image_640x480.jpg",
                "Images\\image_1280x720.jpg",
                "Images\\image_1920x1080.jpg"
            };

            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);

            foreach (var inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + "_masked.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                DateTime start = DateTime.Now;

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached) image.CacheData();

                    int x = Math.Min(10, image.Width - 1);
                    int y = Math.Min(10, image.Height - 1);
                    MagicWandTool.Select(image, new MagicWandSettings(x, y)).Apply();

                    image.Save(outputPath, new PngOptions());
                }

                DateTime end = DateTime.Now;
                TimeSpan elapsed = end - start;
                Console.WriteLine($"{inputPath}: {elapsed.TotalMilliseconds} ms");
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
 * 1. When you need to benchmark how long Aspose.Imaging's MagicWandTool takes to create a selection mask for JPEG images of various sizes in a C# application.
 * 2. When you want to automatically generate PNG masks for photos as a preprocessing step before further image compositing or analysis.
 * 3. When you are optimizing the performance of background removal in a batch processing pipeline that uses Aspose.Imaging's raster caching and Magic Wand selection.
 * 4. When you need to verify that caching raster data improves the speed of Magic Wand selections on large resolution images.
 * 5. When you are building a diagnostic tool that logs processing times for different image resolutions to help choose optimal dimensions for a web‑service workflow.
 */
