// HOW-TO: Create Timestamped Merged JPEG Images Horizontally and Vertically in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input JPEG file paths
            string[] inputPaths = new string[]
            {
                "image1.jpg",
                "image2.jpg",
                "image3.jpg"
            };

            // Validate input files
            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
            }

            // Collect image sizes
            List<Size> sizes = new List<Size>();
            foreach (string path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    sizes.Add(img.Size);
                }
            }

            // Calculate canvas size for horizontal merge
            int horizWidth = 0;
            int horizHeight = 0;
            foreach (Size sz in sizes)
            {
                horizWidth += sz.Width;
                if (sz.Height > horizHeight) horizHeight = sz.Height;
            }

            // Calculate canvas size for vertical merge
            int vertWidth = 0;
            int vertHeight = 0;
            foreach (Size sz in sizes)
            {
                if (sz.Width > vertWidth) vertWidth = sz.Width;
                vertHeight += sz.Height;
            }

            // Prepare output filenames with timestamp
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string baseName = Path.GetFileNameWithoutExtension(inputPaths[0]);
            string outputDir = "Output";

            string horizOutputPath = Path.Combine(outputDir, $"{baseName}_{timestamp}_horizontal.jpg");
            string vertOutputPath = Path.Combine(outputDir, $"{baseName}_{timestamp}_vertical.jpg");

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(horizOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(vertOutputPath));

            // Horizontal merge
            Source horizSource = new FileCreateSource(horizOutputPath, false);
            JpegOptions horizOptions = new JpegOptions() { Source = horizSource, Quality = 100 };
            using (JpegImage horizCanvas = (JpegImage)Image.Create(horizOptions, horizWidth, horizHeight))
            {
                int offsetX = 0;
                foreach (string path in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        horizCanvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }
                horizCanvas.Save();
            }

            // Vertical merge
            Source vertSource = new FileCreateSource(vertOutputPath, false);
            JpegOptions vertOptions = new JpegOptions() { Source = vertSource, Quality = 100 };
            using (JpegImage vertCanvas = (JpegImage)Image.Create(vertOptions, vertWidth, vertHeight))
            {
                int offsetY = 0;
                foreach (string path in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        Rectangle bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        vertCanvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
                    }
                }
                vertCanvas.Save();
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
 * 1. When you need to combine multiple product photos into a single side‑by‑side JPEG and keep each result uniquely identified by a timestamp.
 * 2. When generating a daily report that stitches together scanned receipts into one vertical JPEG file with a time‑stamped name for audit tracking.
 * 3. When building a web service that merges user‑uploaded images and stores the merged output with a unique timestamp to avoid filename collisions.
 * 4. When automating the creation of composite marketing banners from several JPEG assets and requiring the output files to include the generation time in their names.
 * 5. When archiving surveillance snapshots by merging them into a single image and appending a timestamp to the filename for easy chronological retrieval.
 */
