// HOW-TO: Batch Convert SVG Icons to 32‑Bit PNGs in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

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

            foreach (string file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string outputPath = Path.Combine(outputDirectory, fileName + ".png");

                using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(file))
                {
                    var pngOptions = new PngOptions();
                    pngOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height,
                        BackgroundColor = Aspose.Imaging.Color.Transparent
                    };
                    svgImage.Save(outputPath, pngOptions);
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
 * 1. When you need to automatically turn a folder of SVG UI icons into high‑quality 32‑bit PNG files for use in a Windows application.
 * 2. When you want to generate web‑ready PNG assets from designer‑provided SVG logos without manually opening each file.
 * 3. When a build pipeline must rasterize vector graphics to PNG with a transparent background to keep image layers intact.
 * 4. When you are creating a sprite sheet and first need each SVG element saved as an individual PNG of the same size.
 * 5. When you have to preprocess SVG assets for a game engine that only accepts PNG textures, ensuring consistent dimensions and color depth.
 */
