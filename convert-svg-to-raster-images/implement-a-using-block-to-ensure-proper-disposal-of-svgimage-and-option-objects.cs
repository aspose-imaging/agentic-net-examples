// HOW-TO: Convert SVG To PNG With Proper Disposal In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.svg";
            string outputPath = "Output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (SvgImage svgImage = (SvgImage)Image.Load(inputPath))
            {
                using (PngOptions pngOptions = new PngOptions())
                {
                    svgImage.Save(outputPath, pngOptions);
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
 * 1. When you need to generate PNG thumbnails from SVG logos for a web application.
 * 2. When you must batch‑convert user‑uploaded SVG graphics to PNG for email attachments.
 * 3. When you want to ensure memory is released by disposing SvgImage and options objects after conversion.
 * 4. When you are integrating Aspose.Imaging into a server‑side service that processes vector images into raster format.
 * 5. When you need to validate the existence of an SVG file and create the output folder before saving the PNG.
 */
