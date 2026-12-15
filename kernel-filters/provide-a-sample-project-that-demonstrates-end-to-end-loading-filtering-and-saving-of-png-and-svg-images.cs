// HOW-TO: Resize PNG and Convert SVG to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string pngInputPath = "input.png";
            string svgInputPath = "input.svg";
            string pngOutputPath = "output\\filtered.png";
            string svgOutputPath = "output\\svg_converted.png";

            // Verify PNG input exists
            if (!File.Exists(pngInputPath))
            {
                Console.Error.WriteLine($"File not found: {pngInputPath}");
                return;
            }

            // Verify SVG input exists
            if (!File.Exists(svgInputPath))
            {
                Console.Error.WriteLine($"File not found: {svgInputPath}");
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(pngOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(svgOutputPath));

            // Load PNG image, apply simple resize filter, and save
            using (Image pngImage = Image.Load(pngInputPath))
            {
                int newWidth = pngImage.Width / 2;
                int newHeight = pngImage.Height / 2;
                pngImage.Resize(newWidth, newHeight);
                var pngOptions = new PngOptions();
                pngImage.Save(pngOutputPath, pngOptions);
            }

            // Load SVG image and convert to PNG
            using (SvgImage svgImage = (SvgImage)Image.Load(svgInputPath))
            {
                var pngOptions = new PngOptions();
                svgImage.Save(svgOutputPath, pngOptions);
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
 * 1. When you need to shrink large PNG files before uploading them to a web server.
 * 2. When you must generate raster PNG thumbnails from vector SVG assets for mobile apps.
 * 3. When you want to automate batch processing of mixed PNG and SVG images in a .NET service.
 * 4. When you need to ensure consistent output directories and handle missing source files gracefully.
 * 5. When you are building a reporting tool that combines resized PNG charts with converted SVG diagrams.
 */
