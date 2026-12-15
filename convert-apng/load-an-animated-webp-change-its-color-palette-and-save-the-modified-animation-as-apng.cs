// HOW-TO: Convert Animated WebP To Grayscale APNG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Apng;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/animation.webp";
            string outputPath = "Output/modified.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterCachedImage rci = image as RasterCachedImage;
                if (rci != null)
                {
                    if (!rci.IsCached) rci.CacheData();
                    rci.Grayscale();
                }

                using (ApngOptions apngOptions = new ApngOptions())
                {
                    apngOptions.Source = new FileCreateSource(outputPath, false);
                    image.Save(outputPath, apngOptions);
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
 * 1. When you need to display a lightweight animated image on a web page that only supports APNG, you can convert an animated WebP to a grayscale APNG using C# and Aspose.Imaging.
 * 2. When creating a visual theme that requires all animation frames to share a single color palette, you can load an animated WebP, apply a grayscale filter, and save it as an APNG for consistent styling.
 * 3. When optimizing image assets for a mobile game that prefers APNG for transparency and wants reduced color complexity, this code converts the animation and caches the raster data for faster rendering.
 * 4. When a content management system must re‑encode user‑uploaded animated WebP files into a format compatible with older browsers, you can programmatically transform them to grayscale APNG files in .NET.
 * 5. When generating batch reports that include animated charts, you can automate the conversion of source WebP animations to grayscale APNGs to ensure uniform appearance across PDF exports.
 */
