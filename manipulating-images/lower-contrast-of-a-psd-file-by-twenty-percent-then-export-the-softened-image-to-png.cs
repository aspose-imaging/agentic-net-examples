// HOW-TO: Lower Contrast of PSD by 20% and Save as PNG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input\\input.psd";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster != null)
                {
                    raster.AdjustContrast(0.8f);
                }

                PngOptions pngOptions = new PngOptions();
                pngOptions.Source = new FileCreateSource(outputPath, false);
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to reduce the visual intensity of a Photoshop PSD before delivering a lighter‑weight PNG to a web client.
 * 2. When an automated batch job must normalize contrast across multiple PSD assets and store the results as PNG files for a content management system.
 * 3. When a desktop application needs to programmatically soften a layered design by 20 % contrast and export it for use in mobile app assets.
 * 4. When integrating Aspose.Imaging in a C# service to prepare print‑ready PSDs with lower contrast for preview thumbnails in PNG format.
 * 5. When converting legacy PSD files to PNG while applying a consistent contrast reduction to improve readability in documentation screenshots.
 */
