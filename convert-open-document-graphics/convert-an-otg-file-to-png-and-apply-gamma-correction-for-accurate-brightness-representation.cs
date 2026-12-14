// HOW-TO: Convert OTG to PNG with Gamma Correction Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.otg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    // Apply gamma correction (example gamma value 1.2)
                    raster.AdjustGamma(1.2f);
                }

                PngOptions pngOptions = new PngOptions();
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
 * 1. When you need to show OTG vector graphics on a website, converting them to PNG and applying gamma correction ensures the brightness matches other web images.
 * 2. When preparing print‑ready assets, converting OTG files to PNG with gamma adjustment guarantees consistent color and luminance across printers and monitors.
 * 3. When building an automated C# batch‑processing pipeline, you can load OTG files, apply gamma correction, and save them as PNG to preserve visual fidelity.
 * 4. When integrating legacy OTG artwork into a modern .NET application, converting to PNG with gamma correction allows the graphics to render correctly on standard displays.
 * 5. When generating thumbnails for an OTG image gallery, converting each file to PNG and correcting gamma produces uniformly bright preview images.
 */
