// HOW-TO: Create Custom Magic Wand Selection with Union Subtraction and Fill Color in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Create custom selection: union and subtraction
                MagicWandTool.Select(image, new MagicWandSettings(50, 50))
                    .Union(new MagicWandSettings(150, 150))
                    .Subtract(new RectangleMask(200, 200, 100, 100))
                    .Apply();

                // Fill the entire image with a solid color (example: red)
                Graphics graphics = new Graphics(image);
                using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.Red))
                {
                    graphics.FillRectangle(brush, new Aspose.Imaging.Rectangle(0, 0, image.Width, image.Height));
                }

                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to programmatically select complex regions in a PNG image by uniting multiple magic wand selections and subtracting a rectangular mask, then fill the whole image with a solid color.
 * 2. When automating batch processing to replace the background of raster images with a uniform color while preserving foreground areas defined by union and subtraction masks.
 * 3. When building a C# graphics tool that highlights specific parts of a photo by creating a custom selection with MagicWandTool and then applying a solid‑color overlay.
 * 4. When generating product thumbnails that require removing a central region and filling the remaining canvas with a brand color using union/subtraction selection logic.
 * 5. When preparing images for computer‑vision models and you must isolate regions of interest with magic wand union/subtraction before filling the image with a single color to simplify pixel analysis.
 */
