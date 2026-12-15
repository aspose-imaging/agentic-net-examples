// HOW-TO: Apply 5x5 Blur with Brightness Boost to BMP in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output\\output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] customKernel = new double[,]
            {
                { 0.05, 0.05, 0.05, 0.05, 0.05 },
                { 0.05, 0.05, 0.05, 0.05, 0.05 },
                { 0.05, 0.05, 0.05, 0.05, 0.05 },
                { 0.05, 0.05, 0.05, 0.05, 0.05 },
                { 0.05, 0.05, 0.05, 0.05, 0.05 }
            };

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel);
                image.Filter(image.Bounds, filterOptions);

                var saveOptions = new BmpOptions();
                image.Save(outputPath, saveOptions);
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
 * 1. When you need to soften a BMP photograph while slightly brightening it for a web gallery using Aspose.Imaging in C#.
 * 2. When you want to preprocess scanned BMP documents by applying a uniform blur and increasing overall luminance before OCR.
 * 3. When you are creating a game asset pipeline that requires a consistent 5×5 blur and brightness adjustment on BMP textures.
 * 4. When you need to batch‑process BMP screenshots to reduce noise and enhance visibility for reporting tools.
 * 5. When you are implementing a custom filter in a C# application to improve the visual quality of BMP images for print previews.
 */
