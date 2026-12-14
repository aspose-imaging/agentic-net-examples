// HOW-TO: Convert EPS to Grayscale PNG and SVG with Error Handling in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.eps";
            string outputPngPath = "output\\output.png";
            string outputSvgPath = "output\\output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPngPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputSvgPath));

            Image image;
            try
            {
                image = Image.Load(inputPath);
            }
            catch (Exception loadEx)
            {
                Console.Error.WriteLine($"Error loading EPS: {loadEx.Message}");
                return;
            }

            var pngOptions = new PngOptions
            {
                ColorType = PngColorType.Grayscale
            };
            image.Save(outputPngPath, pngOptions);

            var svgOptions = new SvgOptions();
            image.Save(outputSvgPath, svgOptions);

            image.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to safely convert a vector EPS file to a grayscale PNG for printing while ensuring missing files are reported.
 * 2. When you want to generate an SVG version of an EPS artwork for web display and need to handle load failures gracefully.
 * 3. When your application must create output directories automatically before saving converted images from EPS sources.
 * 4. When you need to catch and log any exceptions during image processing to prevent crashes in a C# service.
 * 5. When you require both raster (PNG) and vector (SVG) outputs from a single EPS input in a .NET batch conversion tool.
 */
