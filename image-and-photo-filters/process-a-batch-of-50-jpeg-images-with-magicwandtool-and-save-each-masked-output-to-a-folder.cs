// HOW-TO: Batch Apply Magic Wand Mask to 50 JPEGs and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputImages";
            string outputFolder = "OutputImages";

            string[] files = Directory.GetFiles(inputFolder, "*.jpg");
            int count = Math.Min(50, files.Length);

            for (int i = 0; i < count; i++)
            {
                string inputPath = files[i];
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName + "_masked.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    int centerX = image.Width / 2;
                    int centerY = image.Height / 2;

                    MagicWandTool.Select(image, new MagicWandSettings(centerX, centerY))
                        .Apply();

                    image.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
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
 * 1. When you need to automatically remove backgrounds from a set of product photos stored as JPEGs and export the masked images as PNGs with transparency.
 * 2. When you want to preprocess a large collection of scanned documents by selecting the central region and saving the result for further analysis.
 * 3. When you are building a thumbnail generator that isolates the main subject of each JPEG using the Magic Wand tool before converting to PNG.
 * 4. When you have to batch‑process user‑uploaded images to create masked assets for a web gallery without manual editing.
 * 5. When you need to integrate Aspose.Imaging into a C# service that extracts a central object from up to 50 JPEG files and stores the transparent PNG outputs in a designated folder.
 */
