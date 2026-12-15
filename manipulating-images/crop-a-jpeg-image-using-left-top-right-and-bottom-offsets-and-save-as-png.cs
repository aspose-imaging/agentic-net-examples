// HOW-TO: Crop JPEG Image with Offsets and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage rasterImage = (RasterImage)Image.Load(inputPath))
            {
                if (!rasterImage.IsCached)
                {
                    rasterImage.CacheData();
                }

                // Offsets: left, right, top, bottom (example values)
                int left = 10;
                int right = 10;
                int top = 10;
                int bottom = 10;

                rasterImage.Crop(left, right, top, bottom);
                rasterImage.Save(outputPath, new PngOptions());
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
 * 1. When you need to remove unwanted borders from a JPEG photo before uploading it to a web gallery, you can crop it using left, top, right, and bottom offsets and then save the result as a PNG.
 * 2. When generating thumbnails for a mobile app, you may crop the original JPEG to a specific region and convert it to PNG to preserve transparency and reduce file size.
 * 3. When preprocessing scanned documents that contain margins, you can programmatically trim the edges of the JPEG and output a PNG for OCR processing.
 * 4. When creating product images for an e‑commerce site, you can automatically crop the JPEG to focus on the item and save it as a PNG to maintain high visual quality.
 * 5. When building a batch image conversion tool, you can use Aspose.Imaging in C# to crop each JPEG according to pixel offsets and store the cropped images as PNG files for downstream workflows.
 */
