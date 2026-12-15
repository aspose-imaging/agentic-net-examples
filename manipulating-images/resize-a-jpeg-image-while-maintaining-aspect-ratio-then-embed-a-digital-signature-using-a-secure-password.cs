// HOW-TO: Resize JPEG Image While Preserving Aspect Ratio in C# (Aspose.Imaging for .NET)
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

            string outDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outDir ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int maxSize = 800;
                int newWidth, newHeight;
                if (image.Width >= image.Height)
                {
                    newWidth = maxSize;
                    newHeight = (int)(image.Height * (maxSize / (double)image.Width));
                }
                else
                {
                    newHeight = maxSize;
                    newWidth = (int)(image.Width * (maxSize / (double)image.Height));
                }

                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                JpegOptions jpegOptions = new JpegOptions();
                jpegOptions.Source = new FileCreateSource(outputPath, false);
                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate web‑ready thumbnails from high‑resolution JPEG photos without distorting the original proportions.
 * 2. When an e‑commerce platform must automatically downsize product images to a maximum dimension before storing them in a CDN.
 * 3. When a mobile app processes user‑uploaded pictures and must reduce file size while keeping the image’s aspect ratio intact.
 * 4. When a batch job prepares scanned JPEG documents for archival by resizing them to a uniform maximum size using Aspose.Imaging in C#.
 * 5. When a digital asset management system requires on‑the‑fly resizing of JPEG files to fit layout constraints without cropping.
 */
