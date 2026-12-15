// HOW-TO: Convert WMF to SVG with White Background Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                var svgOptions = new SvgOptions();
                var rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = image.Width,
                    PageHeight = image.Height,
                    BackgroundColor = Aspose.Imaging.Color.White
                };
                svgOptions.VectorRasterizationOptions = rasterOptions;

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
 * 1. When you need to embed legacy WMF graphics into a web page that only supports SVG, you can convert the WMF to SVG and ensure the background is white for consistent rendering.
 * 2. When generating printable vector assets from old Windows Metafile diagrams, you can rasterize them to SVG with a white canvas to avoid transparent backgrounds that cause printing issues.
 * 3. When modernizing a desktop application's UI assets, you can batch‑process WMF icons to SVG format with a solid white background to match the new design language.
 * 4. When creating responsive reports that include WMF charts, converting them to SVG with a white background ensures they scale cleanly on different devices without unwanted background colors.
 * 5. When integrating third‑party WMF logos into a cross‑platform .NET application, you can use this code to convert them to SVG with a white background so they display correctly on both Windows and non‑Windows platforms.
 */
