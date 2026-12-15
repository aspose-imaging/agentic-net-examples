// HOW-TO: Batch Convert SVG Icons to Monochrome PNGs in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.svg");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(inputPath))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var pngOptions = new PngOptions();
                        svgImage.Save(ms, pngOptions);
                        ms.Position = 0;

                        using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(ms))
                        {
                            raster.Grayscale();
                            raster.BinarizeOtsu();

                            var outOptions = new PngOptions();
                            raster.Save(outputPath, outOptions);
                        }
                    }
                }
            }

            Console.WriteLine("Conversion completed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate dark‑theme ready icons by converting a library of SVG vector assets into black‑and‑white PNG files for use in Windows or mobile applications.
 * 2. When an automated build pipeline must process dozens of SVG logos and output high‑contrast PNGs that are grayscale and Otsu‑binarized for accessibility compliance.
 * 3. When a UI designer provides SVG symbols and you require a C# script to batch‑convert them to monochrome PNGs for embedding in resource‑constrained embedded devices.
 * 4. When a web service needs to serve optimized, single‑color PNG thumbnails of SVG icons, and you want to perform the conversion and binarization on the server using Aspose.Imaging.
 * 5. When you are preparing assets for a game’s night‑mode UI and must programmatically turn SVG icons into crisp black‑and‑white PNG sprites using C#.
 */
