// HOW-TO: Generate PNG Masks for All JPEGs in Subfolders Using Magic Wand in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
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
            string inputRoot = "Input";
            string outputRoot = "Masks";

            Directory.CreateDirectory(outputRoot);

            var jpegFiles = Directory.GetFiles(inputRoot, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (var inputPath in jpegFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string relativePath = Path.GetRelativePath(inputRoot, inputPath);
                string outputPath = Path.Combine(outputRoot, Path.ChangeExtension(relativePath, ".png"));
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    int centerX = image.Width / 2;
                    int centerY = image.Height / 2;

                    MagicWandTool.Select(image, new MagicWandSettings(centerX, centerY))
                        .Apply();

                    PngOptions pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to automatically create selection masks for a large collection of JPEG photos stored in nested directories, such as preparing assets for background removal.
 * 2. When you want to batch process images to isolate central objects using the Magic Wand tool and save the resulting masks as PNG files for further editing in graphic software.
 * 3. When you are building a preprocessing pipeline that extracts region‑of‑interest masks from product photos before feeding them into a machine‑learning model.
 * 4. When you must maintain the original folder hierarchy while generating corresponding mask files for each image to keep source‑to‑mask mapping clear.
 * 5. When you require a simple C# script that traverses subfolders, applies a center‑point selection, and outputs transparent PNG masks without manual intervention.
 */
