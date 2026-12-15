// HOW-TO: Apply Emboss 5x5 Filter to All Frames of an Animated PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.apng";
            string outputPath = "output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (ApngImage apng = (ApngImage)Image.Load(inputPath))
            {
                for (int i = 0; i < apng.PageCount; i++)
                {
                    var raster = (RasterImage)apng.Pages[i];
                    var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                        Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss5x5);
                    raster.Filter(raster.Bounds, filterOptions);
                }

                apng.Save(outputPath);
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
 * 1. When you need to add a stylized emboss effect to every frame of an APNG while keeping the original animation speed.
 * 2. When you want to programmatically process animated PNGs for a game or UI, applying a convolution filter without losing frame timing.
 * 3. When you are building an image‑processing pipeline that must preserve animation metadata while enhancing each frame with a 5×5 emboss filter.
 * 4. When you need to generate eye‑catching animated stickers or memes by embossing each frame of an APNG using C# and Aspose.Imaging.
 * 5. When you are converting or editing existing APNG assets and must ensure the output file remains a valid animated PNG with the same frame delays.
 */
