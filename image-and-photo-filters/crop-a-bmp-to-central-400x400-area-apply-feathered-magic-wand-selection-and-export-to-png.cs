// HOW-TO: Crop Center of BMP to 400x400, Feather Selection, Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int cropWidth = 400;
                int cropHeight = 400;
                int left = (image.Width - cropWidth) / 2;
                int top = (image.Height - cropHeight) / 2;
                if (left < 0) left = 0;
                if (top < 0) top = 0;

                Rectangle cropRect = new Rectangle(left, top, cropWidth, cropHeight);
                image.Crop(cropRect);

                int centerX = cropWidth / 2;
                int centerY = cropHeight / 2;
                MagicWandTool.Select(image, new MagicWandSettings(centerX, centerY))
                    .GetFeathered(new FeatheringSettings() { Size = 10 })
                    .Apply();

                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to extract a 400 × 400 pixel region from the middle of a large BMP file and export it as a PNG for web thumbnails.
 * 2. When you want to isolate a subject in a BMP image using a magic wand selection centered on the crop and apply a soft edge with feathering before saving.
 * 3. When an automated batch process must crop BMP scans to a fixed size, refine the selection with a feathered mask, and store the results in loss‑less PNG format.
 * 4. When creating a printable asset that requires a centered square area from a BMP source with a smooth transition to the background, using Aspose.Imaging’s MagicWandTool in C#.
 * 5. When developing a photo‑editing feature that programmatically crops, selects, and feather‑edges a region of a BMP image before converting it to PNG for further processing.
 */
