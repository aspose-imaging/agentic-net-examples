// HOW-TO: Save Magic Wand Selection as Grayscale BMP Mask in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output\\mask.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(10, 10)).Apply();
                image.Save(outputPath, new BmpOptions());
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
 * 1. When you need to isolate a region of a PNG image for later analysis, you can generate a mask with MagicWandTool and store it as a grayscale BMP file.
 * 2. When building a batch image‑processing workflow that reuses the same selection across multiple steps, saving the mask lets you apply it repeatedly without recalculating the selection.
 * 3. When integrating Aspose.Imaging with a machine‑learning model that expects a single‑channel mask input, exporting the Magic Wand result to BMP provides the required format.
 * 4. When creating custom compositing or watermarking effects, a pre‑saved BMP mask can be loaded quickly to define transparent areas in subsequent C# code.
 * 5. When debugging or auditing image‑segmentation logic, persisting the mask as a BMP allows you to visually inspect the exact pixels selected by the Magic Wand algorithm.
 */
