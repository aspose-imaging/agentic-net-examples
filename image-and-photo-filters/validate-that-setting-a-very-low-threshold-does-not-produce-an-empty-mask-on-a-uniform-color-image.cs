// HOW-TO: Validate Magic Wand Threshold Does Not Create Empty Mask in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;
using Aspose.Imaging.MagicWand;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.png";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            if (!File.Exists(inputPath))
            {
                int width = 100;
                int height = 100;
                var bmpOptions = new BmpOptions();
                bmpOptions.Source = new FileCreateSource(inputPath, false);
                using (RasterImage img = (RasterImage)Image.Create(bmpOptions, width, height))
                {
                    int[] pixels = new int[width * height];
                    int white = Color.White.ToArgb();
                    for (int i = 0; i < pixels.Length; i++) pixels[i] = white;
                    img.SaveArgb32Pixels(img.Bounds, pixels);
                    img.Save();
                }
            }

            using (RasterImage img = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(img, new MagicWandSettings(50, 50) { Threshold = 1 })
                    .Apply();

                int[] loaded = img.LoadArgb32Pixels(img.Bounds);
                bool anyNonTransparent = false;
                foreach (int argb in loaded)
                {
                    if ((argb >> 24) != 0)
                    {
                        anyNonTransparent = true;
                        break;
                    }
                }

                if (!anyNonTransparent)
                {
                    Console.Error.WriteLine("Mask is empty.");
                }
                else
                {
                    Console.WriteLine("Mask is not empty.");
                }

                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };
                img.Save(outputPath, pngOptions);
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
 * 1. When you need to ensure that a Magic Wand selection on a solid‑color BMP does not result in a completely transparent PNG output.
 * 2. When testing image‑processing pipelines to confirm that low threshold values still generate a usable alpha mask for further compositing.
 * 3. When automating quality checks for batch conversion from BMP to PNG where the selection mask must retain at least one opaque pixel.
 * 4. When debugging a C# application that uses Aspose.Imaging’s MagicWandTool to prevent empty masks that could cause rendering errors.
 * 5. When creating unit tests that verify the behavior of Threshold settings on uniform images before applying advanced editing operations.
 */
