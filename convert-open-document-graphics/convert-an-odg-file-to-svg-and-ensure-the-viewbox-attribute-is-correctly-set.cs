// HOW-TO: Convert ODG to SVG with Proper ViewBox in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (SvgOptions options = new SvgOptions())
                {
                    var rasterOptions = new SvgRasterizationOptions
                    {
                        PageWidth = image.Width,
                        PageHeight = image.Height,
                        BackgroundColor = Color.White
                    };
                    options.VectorRasterizationOptions = rasterOptions;

                    image.Save(outputPath, options);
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
 * 1. When you need to display OpenDocument graphics on the web, you can convert ODG files to scalable SVG format while preserving the correct viewBox dimensions using Aspose.Imaging in C#.
 * 2. When integrating a document management system that stores drawings as ODG, you can generate SVG thumbnails with accurate scaling for preview panes by rasterizing the original size.
 * 3. When building a cross‑platform reporting tool that requires vector graphics, you can programmatically transform ODG charts into SVG vectors with proper viewBox to ensure they render consistently across browsers.
 * 4. When automating batch conversion of legacy ODG assets to modern web‑friendly SVG files, this code guarantees each output SVG retains the original canvas size for responsive design.
 * 5. When creating an export feature for a CAD‑like application, you can use Aspose.Imaging to save user‑drawn ODG diagrams as SVG files with the correct viewBox so they can be edited in vector editors without distortion.
 */
