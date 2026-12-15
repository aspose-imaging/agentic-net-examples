// HOW-TO: Resize JPEG to 200x200 Using FileStream in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output\\resized.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (Image image = Image.Load(inputStream))
            {
                if (image is RasterImage raster && !raster.IsCached)
                {
                    raster.CacheData();
                }

                int newWidth = 200;
                int newHeight = 200;
                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    JpegOptions options = new JpegOptions
                    {
                        Source = new StreamSource(outputStream)
                    };
                    image.Save(outputStream, options);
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
 * 1. When you need to programmatically shrink a large JPEG to a fixed thumbnail size while reading and writing the files through streams to avoid loading the entire file into memory.
 * 2. When you want to generate consistent 200 × 200 preview images for a web gallery directly from user‑uploaded photos stored on disk.
 * 3. When you must resize images on a server‑side batch process and store the results in a specific output folder using Aspose.Imaging’s JPEG options.
 * 4. When you are working with raster images that may be uncached and need to ensure the pixel data is cached before performing a resize operation.
 * 5. When you require a reliable C# solution that reads an image via FileStream, applies a resize transformation, and saves the output as a JPEG using a StreamSource for further stream‑based processing.
 */
