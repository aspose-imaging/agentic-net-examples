// HOW-TO: Merge Multiple JPEG Images Vertically into a PNG Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputPath = "Output/merged.png";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            string[] jpgFiles = Directory.GetFiles(inputDirectory, "*.jpg");
            string[] jpegFiles = Directory.GetFiles(inputDirectory, "*.jpeg");
            var allFiles = jpgFiles.Concat(jpegFiles).ToArray();

            if (allFiles.Length == 0)
            {
                Console.Error.WriteLine("No JPEG files found.");
                return;
            }

            var imageInfos = new List<(string Path, int Width, int Height)>();
            object lockObj = new object();

            System.Threading.Tasks.Parallel.ForEach(allFiles, file =>
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    return;
                }

                using (RasterImage img = (RasterImage)Image.Load(file))
                {
                    var info = (file, img.Width, img.Height);
                    lock (lockObj)
                    {
                        imageInfos.Add(info);
                    }
                }
            });

            int canvasWidth = imageInfos.Max(i => i.Width);
            int canvasHeight = imageInfos.Sum(i => i.Height);

            PngOptions pngOptions = new PngOptions
            {
                Source = new FileCreateSource(outputPath, false)
            };

            using (RasterImage canvas = (RasterImage)Image.Create(pngOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (var info in imageInfos)
                {
                    using (RasterImage img = (RasterImage)Image.Load(info.Path))
                    {
                        var bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
                    }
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
 * 1. When you need to combine a series of scanned receipts stored as JPEG files into a single PNG report for easy sharing.
 * 2. When an e‑commerce site wants to create a vertical product collage from multiple JPEG product photos and serve it as a PNG thumbnail.
 * 3. When a batch‑processing script must quickly load dozens of JPEG screenshots in parallel, stitch them together, and output a high‑resolution PNG for documentation.
 * 4. When a mobile app backend has to merge user‑uploaded JPEG images into one PNG banner without blocking the main thread.
 * 5. When a digital archive requires consolidating JPEG pages of a scanned book into a single PNG image for archival storage.
 */
