// HOW-TO: Subtract Unwanted Area, Feather Edges, and Save PNG as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output/output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(10, 10))
                    .Subtract(new RectangleMask(50, 50, 100, 100))
                    .GetFeathered(new FeatheringSettings() { Size = 5 })
                    .Apply();

                GifOptions gifOptions = new GifOptions();
                image.Save(outputPath, gifOptions);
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
 * 1. When you need to remove a specific rectangular portion from a PNG and smooth the border before creating an animated GIF for web use.
 * 2. When preparing product photos where a logo or watermark must be cut out and the surrounding edges blended to avoid harsh lines in the final GIF.
 * 3. When generating GIF thumbnails from screenshots and you want to exclude a UI element by subtracting its area and feathering the cutout for a professional look.
 * 4. When automating image cleanup in a batch process that requires masking out unwanted background sections and applying feathering before saving the result as a GIF file.
 * 5. When building a C# application that uses Aspose.Imaging’s MagicWand tool to refine masks, soften edges, and export the edited image to GIF format for email attachments.
 */
