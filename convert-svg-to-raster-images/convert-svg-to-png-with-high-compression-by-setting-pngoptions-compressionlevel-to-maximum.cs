// HOW-TO: Convert SVG to PNG with Maximum Compression Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.svg");
            string outputPath = Path.Combine("Output", "sample.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (SvgImage svgImage = (SvgImage)Image.Load(inputPath))
            using (PngOptions pngOptions = new PngOptions
            {
                CompressionLevel = 9,
                Source = new FileCreateSource(outputPath, false)
            })
            {
                svgImage.Save(outputPath, pngOptions);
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
 * 1. When a web application needs to serve scalable vector graphics as smaller PNG files for browsers that don’t support SVG, this code converts the SVG to a highly compressed PNG.
 * 2. When generating thumbnails for a product catalog, developers can use this snippet to turn SVG icons into lightweight PNG previews with maximum compression to reduce page load time.
 * 3. When preparing assets for email newsletters, the code helps convert SVG logos to PNG format while minimizing file size to stay within email client size limits.
 * 4. When automating a build pipeline that bundles UI assets, this example enables batch conversion of SVG design files to compressed PNGs for faster deployment.
 * 5. When archiving graphic resources, developers can use the snippet to store SVG images as PNGs with the smallest possible size without losing visual fidelity.
 */
