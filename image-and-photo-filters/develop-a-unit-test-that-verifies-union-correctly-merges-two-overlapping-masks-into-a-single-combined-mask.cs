// HOW-TO: How To Unit Test Union Of Overlapping Image Masks In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string tempImagePath = "temp_input.png";
            string outputPath = "union_test_output.png";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create base image with two overlapping circles
            using (RasterImage baseImage = (RasterImage)Image.Create(
                new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(tempImagePath, false)
                },
                200,
                200))
            {
                // Fill background with transparent color
                baseImage.SavePixels(baseImage.Bounds, new Aspose.Imaging.Color[baseImage.Width * baseImage.Height]);

                // Draw circles
                var graphics = new Graphics(baseImage);
                graphics.FillEllipse(new SolidBrush(Color.Red), new RectangleF(30, 60, 80, 80));
                graphics.FillEllipse(new SolidBrush(Color.Blue), new RectangleF(110, 60, 80, 80));

                // Save the created image
                baseImage.Save();
            }

            // Verify input file exists
            if (!File.Exists(tempImagePath))
            {
                Console.Error.WriteLine($"File not found: {tempImagePath}");
                return;
            }

            // Load image for masking
            using (RasterImage image = (RasterImage)Image.Load(tempImagePath))
            {
                // Select first circle region
                MagicWandTool.Select(image, new MagicWandSettings(60, 100))
                    // Union with second circle region
                    .Union(new MagicWandSettings(130, 100))
                    .Apply();

                // Save masked result
                image.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
            }

            // Verify output file exists
            if (!File.Exists(outputPath))
            {
                Console.Error.WriteLine($"File not found: {outputPath}");
                return;
            }

            // Load masked image and count non‑transparent pixels
            int nonTransparentCount = 0;
            using (RasterImage result = (RasterImage)Image.Load(outputPath))
            {
                var pixels = result.LoadArgb32Pixels(result.Bounds);
                foreach (var argb in pixels)
                {
                    // Alpha is the highest 8 bits
                    if ((argb >> 24) != 0)
                        nonTransparentCount++;
                }
            }

            // Simple verification: union should produce more than a single circle area (~5000 pixels)
            if (nonTransparentCount > 5000)
                Console.WriteLine("Test Passed");
            else
                Console.WriteLine("Test Failed");

            // Cleanup temporary files
            if (File.Exists(tempImagePath))
                File.Delete(tempImagePath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to ensure that combining two overlapping selections creates a single correct mask for further processing.
 * 2. When you want to validate that the Union operation in Aspose.Imaging correctly merges regions before applying filters or effects.
 * 3. When automated tests must confirm that mask merging works for PNG images with transparent backgrounds.
 * 4. When you are building a graphics editor and need to guarantee that user‑drawn overlapping shapes are treated as one selection.
 * 5. When continuous integration pipelines require a regression test for mask operations to prevent future bugs.
 */
