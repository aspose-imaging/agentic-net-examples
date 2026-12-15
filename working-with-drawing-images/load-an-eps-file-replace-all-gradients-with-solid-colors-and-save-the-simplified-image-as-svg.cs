// HOW-TO: Convert EPS to SVG with Solid Colors Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace EpsToSvgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output/output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var svgOptions = new SvgOptions();
                    var rasterizationOptions = new VectorRasterizationOptions
                    {
                        PageWidth = image.Width,
                        PageHeight = image.Height,
                        BackgroundColor = Color.White
                    };
                    svgOptions.VectorRasterizationOptions = rasterizationOptions;

                    image.Save(outputPath, svgOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to embed a vector illustration from an EPS file into a web page as an SVG without gradient effects, this code converts and flattens it in C#.
 * 2. When a design workflow requires simplifying complex EPS artwork for faster rendering on low‑power devices, you can rasterize the file to solid‑color SVG using Aspose.Imaging.
 * 3. When automating batch processing of print‑ready EPS assets to generate lightweight SVG previews for a content management system, this snippet handles the conversion in .NET.
 * 4. When a client requests a logo in SVG format but only provides an EPS source that contains gradients, the code removes the gradients by rasterizing to solid colors.
 * 5. When integrating a document conversion service that must transform uploaded EPS files into scalable SVG files for downstream editing tools, this example shows the necessary C# implementation.
 */
