// HOW-TO: Resize JPEG Images to Max 1200 Pixels Using Lanczos in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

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

            string[] files = Directory.GetFiles(inputDirectory, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".jpg");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    if (image is RasterImage raster && !raster.IsCached)
                    {
                        raster.CacheData();
                    }

                    int originalWidth = image.Width;
                    int originalHeight = image.Height;

                    int newWidth = originalWidth;
                    int newHeight = originalHeight;

                    if (originalWidth >= originalHeight && originalWidth > 1200)
                    {
                        newWidth = 1200;
                        newHeight = (int)((double)originalHeight * 1200 / originalWidth);
                    }
                    else if (originalHeight > originalWidth && originalHeight > 1200)
                    {
                        newHeight = 1200;
                        newWidth = (int)((double)originalWidth * 1200 / originalHeight);
                    }

                    if (newWidth != originalWidth || newHeight != originalHeight)
                    {
                        image.Resize(newWidth, newHeight, ResizeType.LanczosResample);
                    }

                    image.Save(outputPath);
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
 * 1. When you need to batch‑process a folder of JPEG photos for a web gallery and ensure the longest side does not exceed 1200 pixels while preserving quality with the Lanczos algorithm.
 * 2. When an e‑commerce site must standardize product JPEG images to a maximum dimension of 1200 pixels to improve page‑load speed without noticeable loss of detail.
 * 3. When a mobile application uploads user‑generated JPEGs and the server must downsize each image to meet API size limits using C# and Lanczos resampling.
 * 4. When archiving legacy JPEG collections and you want to reduce storage requirements by resizing each image to a maximum of 1200 pixels while maintaining visual fidelity.
 * 5. When generating thumbnails for a digital asset management system that requires every JPEG’s longest side to be limited to 1200 pixels for consistent display across devices.
 */
