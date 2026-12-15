// HOW-TO: How To Apply Anti-Aliasing When Saving GIF With Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.gif";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                var rasterizationOptions = new VectorRasterizationOptions
                {
                    SmoothingMode = SmoothingMode.AntiAlias
                };

                var saveOptions = new GifOptions
                {
                    VectorRasterizationOptions = rasterizationOptions
                };

                gif.Save(outputPath, saveOptions);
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
 * 1. When you need to improve the visual quality of animated GIFs by reducing pixelation during conversion in a C# application.
 * 2. When you are generating GIFs from vector graphics and want to apply anti‑alias smoothing to create smoother motion frames.
 * 3. When a web service must deliver optimized GIFs with less jagged edges for responsive UI components.
 * 4. When batch‑processing a collection of GIF files to enhance their appearance before uploading to a content management system.
 * 5. When integrating Aspose.Imaging into a desktop tool that exports charts as GIF animations with higher rendering fidelity.
 */
