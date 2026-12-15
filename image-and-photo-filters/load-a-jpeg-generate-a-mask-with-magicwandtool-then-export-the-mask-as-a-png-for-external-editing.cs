// HOW-TO: Create PNG Mask From JPEG Using Magic Wand Tool In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/mask.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int pointX = image.Width / 2;
                int pointY = image.Height / 2;

                MagicWandTool.Select(image, new MagicWandSettings(pointX, pointY))
                    .Apply();

                PngOptions pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                image.Save(outputPath, pngOptions);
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
 * 1. When you need to isolate a central object in a JPEG and export the selection as a PNG mask for further editing in Photoshop or GIMP.
 * 2. When you want to programmatically generate a transparent overlay that highlights a region of interest in an image for UI overlays.
 * 3. When you are building an automated pipeline that extracts masks from product photos to feed into a machine‑learning model.
 * 4. When you need to create a mask file to combine multiple images later, such as compositing a background with a foreground subject.
 * 5. When you are developing a web service that receives JPEG uploads and returns a PNG mask for client‑side image manipulation.
 */
