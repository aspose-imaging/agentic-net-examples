// HOW-TO: Log Progress While Vertically Merging JPEG Images in C# (Aspose.Imaging for .NET)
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
using System.Linq;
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
            string inputDirectory = "Input";
            string outputPath = "Output/merged.jpg";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            if (!Directory.Exists(inputDirectory))
            {
                Console.Error.WriteLine($"Input directory not found: {inputDirectory}");
                return;
            }

            string[] imageFiles = Directory.GetFiles(inputDirectory, "*.jpg");
            if (imageFiles.Length == 0)
            {
                Console.Error.WriteLine("No JPEG files found in the input directory.");
                return;
            }

            List<Size> sizes = new List<Size>();
            foreach (string file in imageFiles)
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    continue;
                }

                using (RasterImage img = (RasterImage)Image.Load(file))
                {
                    sizes.Add(new Size(img.Width, img.Height));
                }
            }

            if (sizes.Count == 0)
            {
                Console.Error.WriteLine("No valid images to process.");
                return;
            }

            int maxWidth = sizes.Max(s => s.Width);
            int totalHeight = sizes.Sum(s => s.Height);

            JpegOptions options = new JpegOptions()
            {
                Source = new FileCreateSource(outputPath, false),
                Quality = 100
            };

            using (JpegImage canvas = (JpegImage)Image.Create(options, maxWidth, totalHeight))
            {
                int offsetY = 0;
                int processed = 0;
                int total = imageFiles.Length;

                foreach (string file in imageFiles)
                {
                    if (!File.Exists(file))
                    {
                        continue;
                    }

                    using (RasterImage img = (RasterImage)Image.Load(file))
                    {
                        Rectangle bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
                    }

                    processed++;
                    int percent = (int)((processed * 100.0) / total);
                    Console.WriteLine($"Progress: {percent}%");
                }

                canvas.Save();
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
 * 1. When you need to combine a series of scanned JPEG pages into a single long image and show a progress indicator to the user.
 * 2. When generating a continuous photo strip from multiple camera shots in a C# application and want to log the merge percentage for debugging.
 * 3. When creating a printable banner by stacking product photos vertically and need to monitor the processing status in logs.
 * 4. When automating archival of daily JPEG screenshots into one file and require progress feedback for long‑running jobs.
 * 5. When building a server‑side service that merges user‑uploaded JPEGs into a single file and must report completion percentages to a monitoring system.
 */
