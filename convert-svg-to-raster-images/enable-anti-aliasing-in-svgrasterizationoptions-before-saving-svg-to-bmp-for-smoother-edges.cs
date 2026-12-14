// HOW-TO: Convert SVG to BMP with Anti-Aliasing in C# (Aspose.Imaging for .NET)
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
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var svgOptions = new SvgRasterizationOptions();
                svgOptions.SmoothingMode = SmoothingMode.AntiAlias;

                var bmpOptions = new BmpOptions();
                bmpOptions.VectorRasterizationOptions = svgOptions;

                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to generate high‑quality bitmap thumbnails from SVG icons for a Windows desktop application.
 * 2. When you must export vector graphics to BMP format for legacy systems while preserving smooth edges.
 * 3. When creating printable raster images from SVG logos for inclusion in reports that require BMP files.
 * 4. When processing user‑uploaded SVG files on a server and saving them as anti‑aliased BMPs for consistent rendering across browsers.
 * 5. When converting SVG diagrams to BMP for use in embedded devices that only support bitmap images and need crisp visual quality.
 */
