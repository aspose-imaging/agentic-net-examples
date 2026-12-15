// HOW-TO: Resize JPEG to 800x600 and Apply Magic Wand Selection in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output\\output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Resize(800, 600);

                int pointX = image.Width / 2;
                int pointY = image.Height / 2;

                MagicWandTool.Select(image, new MagicWandSettings(pointX, pointY) { Threshold = 40 })
                    .Apply();

                image.Save(outputPath);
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
 * 1. When you need to downscale a high‑resolution photo to a web‑friendly size before extracting a region with the Magic Wand tool.
 * 2. When preparing product images for an e‑commerce site, you resize them to 800×600 and select the background for removal using a threshold of 40.
 * 3. When automating batch processing of user‑uploaded JPEGs, you first standardize dimensions then isolate a specific area for further editing.
 * 4. When creating thumbnails that require precise region selection, you resize the image and use the Magic Wand to capture the central object.
 * 5. When integrating image analysis into a C# application, you resize the source picture and apply a Magic Wand mask to identify similar‑colored pixels for segmentation.
 */
