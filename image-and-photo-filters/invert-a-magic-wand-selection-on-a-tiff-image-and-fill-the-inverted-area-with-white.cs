// HOW-TO: Invert Magic Wand Selection on TIFF and Fill Transparent Areas with White in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Invert Magic Wand selection
                MagicWandTool.Select(image, new MagicWandSettings(0, 0))
                    .Invert()
                    .Apply();

                // Fill transparent pixels with white
                int width = image.Width;
                int height = image.Height;
                var rect = new Aspose.Imaging.Rectangle(0, 0, width, height);
                var pixels = image.LoadPixels(rect);
                for (int i = 0; i < pixels.Length; i++)
                {
                    var color = pixels[i];
                    if (color.A == 0)
                    {
                        pixels[i] = Aspose.Imaging.Color.FromArgb(255, 255, 255, 255);
                    }
                }
                image.SavePixels(rect, pixels);

                // Save the result as TIFF
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When you need to remove a background selected by the Magic Wand tool from a scanned TIFF and replace the removed area with a solid white background for printing.
 * 2. When processing multi‑page TIFF documents where you must invert a region selected by color tolerance and ensure any resulting transparent pixels become opaque white before archiving.
 * 3. When preparing medical imaging TIFF files for a web viewer that requires all transparent sections to be filled with white to avoid visual artifacts.
 * 4. When automating batch cleanup of scanned forms in C# and you must invert a Magic Wand selection to keep only the foreground objects while turning the background to white.
 * 5. When converting legacy TIFF graphics that contain alpha channels into fully opaque images by inverting the selection and filling transparent pixels with white using Aspose.Imaging.
 */
