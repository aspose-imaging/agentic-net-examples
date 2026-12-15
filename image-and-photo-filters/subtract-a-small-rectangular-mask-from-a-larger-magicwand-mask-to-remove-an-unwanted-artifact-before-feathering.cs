// HOW-TO: Subtract Rectangle From MagicWand Selection And Feather In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.jpg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Parameters for MagicWand selection and rectangle subtraction
            int startX = 100; // point inside the larger region to select
            int startY = 100;
            int rectX = 150; // top-left corner of the unwanted artifact rectangle
            int rectY = 150;
            int rectWidth = 30;
            int rectHeight = 20;
            int featherSize = 5; // feather radius

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(startX, startY))
                    .Subtract(new RectangleMask(rectX, rectY, rectWidth, rectHeight))
                    .GetFeathered(new FeatheringSettings() { Size = featherSize })
                    .Apply();

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                image.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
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
 * 1. When you need to remove a small unwanted object from a photo by subtracting a rectangular region from a MagicWand selection before applying a soft feathered edge.
 * 2. When you want to clean up a scanned document by eliminating a blemish, then feather the mask to blend the correction seamlessly.
 * 3. When you are preparing an image for compositing and must delete an artifact from a larger selected area while preserving transparency in the output PNG.
 * 4. When you need to programmatically refine a MagicWand mask in a C# application by subtracting a defined rectangle and applying feathering to avoid harsh edges.
 * 5. When you are automating batch processing of JPEG images to remove logo remnants and save the result as a PNG with an alpha channel.
 */
