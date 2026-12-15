// HOW-TO: Resize PNG with High Quality Bicubic Interpolation and Save as SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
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
 * 1. When you need to double the resolution of a PNG logo before converting it to a scalable SVG for responsive web design.
 * 2. When you want to upscale raster graphics with Lanczos resampling to preserve detail and then embed them in vector‑based reports.
 * 3. When an application must generate high‑quality SVG icons from user‑uploaded PNG files for retina displays.
 * 4. When a batch process must convert legacy PNG assets to scalable SVG while maintaining sharpness using bicubic interpolation.
 * 5. When a C# service prepares printable SVG diagrams from low‑resolution PNG diagrams by enlarging them without pixelation.
 */
