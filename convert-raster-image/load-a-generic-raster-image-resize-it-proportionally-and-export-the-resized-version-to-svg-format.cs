// HOW-TO: Resize JPEG Proportionally and Convert to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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

            string inputPath = Path.Combine(inputDirectory, "input.jpg");
            string outputPath = Path.Combine(outputDirectory, "output.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = 200;
                image.ResizeWidthProportionally(newWidth);

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    image.Save(outputPath, svgOptions);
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
 * 1. When a web application needs to generate lightweight vector thumbnails from user‑uploaded JPEG photos for faster page loads.
 * 2. When an e‑commerce platform wants to create scalable product icons from high‑resolution raster images without losing quality.
 * 3. When a reporting tool must embed resized images as SVG graphics to ensure they scale correctly in PDF or HTML outputs.
 * 4. When a mobile app requires proportionally resized images saved as SVG to reduce storage size while maintaining aspect ratio.
 * 5. When a batch processing script has to convert a folder of raster pictures into vector SVG files with a fixed width for consistent branding.
 */
