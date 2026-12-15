// HOW-TO: Find Optimal Magic Wand Threshold for JPEG Background Masking in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);

            int[] thresholds = new int[] { 10, 20, 30, 40, 50 };

            foreach (int threshold in thresholds)
            {
                string outputPath = Path.Combine(outputDirectory, $"masked_{threshold}.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    MagicWandTool.Select(image, new MagicWandSettings(0, 0) { Threshold = threshold })
                                 .Apply();

                    image.Save(outputPath, new PngOptions());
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
 * 1. When you need to automatically isolate a multicolored background in a JPEG and generate transparent PNG masks using different Magic Wand threshold values.
 * 2. When you want to compare how varying threshold settings affect mask quality for image segmentation or background removal tasks.
 * 3. When you are building a preprocessing step that creates multiple mask images to select the best one for further editing or analysis.
 * 4. When you need to batch process a single JPEG and export several PNG masks without manually adjusting the threshold each time.
 * 5. When you are testing image‑processing parameters to achieve optimal background removal for graphic design or computer‑vision pipelines.
 */
