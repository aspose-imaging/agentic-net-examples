// HOW-TO: Batch Convert Images to PNG with 5 Pixel Border Crop in C# (Aspose.Imaging for .NET)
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
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached)
                    {
                        image.CacheData();
                    }

                    Rectangle cropRect = new Rectangle(5, 5, image.Width - 10, image.Height - 10);
                    image.Crop(cropRect);

                    using (PngOptions options = new PngOptions())
                    {
                        options.Source = new FileCreateSource(outputPath, false);
                        image.Save(outputPath, options);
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
 * 1. When you need to process a folder of scanned photos, remove a uniform edge margin, and save them as PNG files for web galleries.
 * 2. When an e‑commerce platform must generate product thumbnails by trimming a 5‑pixel border from each source image and converting them to PNG for consistent display.
 * 3. When a document management system imports various image formats, applies a fixed border crop, and stores the results as PNG to preserve transparency.
 * 4. When a batch script has to prepare assets for a mobile app by cropping a small edge from every image and converting them to PNG to reduce file size.
 * 5. When a legacy archive contains mixed‑format images and you need to standardize them to PNG while automatically removing a constant border before further processing.
 */
