// HOW-TO: Batch Apply Gamma Correction to PSD Files and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "InputPsd";
            string outputDirectory = "OutputPng";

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

            string[] files = Directory.GetFiles(inputDirectory, "*.psd");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage raster = (RasterImage)Image.Load(inputPath))
                {
                    if (!raster.IsCached)
                    {
                        raster.CacheData();
                    }

                    raster.AdjustGamma(0.8f);

                    using (PngOptions pngOptions = new PngOptions())
                    {
                        raster.Save(outputPath, pngOptions);
                    }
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
 * 1. When a designer needs to adjust the brightness of a large set of Photoshop PSD assets for web delivery and convert them to lightweight PNGs automatically.
 * 2. When an e‑commerce platform must preprocess product mockups stored as PSDs, applying gamma correction to ensure consistent visual appearance across browsers before publishing them as PNG thumbnails.
 * 3. When a game developer wants to batch‑convert level background PSD files to PNG sprites with corrected gamma to match the engine’s color profile.
 * 4. When a digital archivist needs to preserve original PSD artwork while creating gamma‑adjusted PNG copies for quick preview in a content management system.
 * 5. When an automated build pipeline has to process incoming PSD files, apply a 0.8 gamma shift, and output PNGs for downstream image‑processing services.
 */
