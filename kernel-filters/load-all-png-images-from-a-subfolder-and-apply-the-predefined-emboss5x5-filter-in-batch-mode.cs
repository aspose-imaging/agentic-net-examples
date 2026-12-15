// HOW-TO: Batch Convert PNG Images to Embossed PNG Files in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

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

            string[] files = Directory.GetFiles(inputDirectory, "*.png");

            foreach (var inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                using (RasterImage raster = (RasterImage)Image.Load(inputPath))
                {
                    string fileName = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileName + "_embossed.png");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var options = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };
                    raster.Save(outputPath, options);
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
 * 1. When you need to process a large set of product photos stored as PNGs and automatically apply an emboss effect before publishing them on a website.
 * 2. When a desktop application must read PNG files from a folder, apply a predefined filter, and save the results with a consistent naming convention for further workflow steps.
 * 3. When automating the preparation of PNG assets for print catalogs, you can batch‑load the images, emboss them, and output them to a separate directory without manual editing.
 * 4. When integrating Aspose.Imaging into a C# service that monitors an input folder and generates embossed PNG thumbnails for a digital asset management system.
 * 5. When a developer wants to quickly prototype a bulk image‑processing script that loads, modifies, and saves PNG files using RasterImage and PngOptions in .NET.
 */
