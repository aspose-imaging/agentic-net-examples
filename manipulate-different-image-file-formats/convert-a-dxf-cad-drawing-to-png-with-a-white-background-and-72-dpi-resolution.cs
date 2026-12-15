// HOW-TO: Convert DXF CAD Drawing To PNG With White Background At 72 DPI In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\drawing.dxf";
        string outputPath = "Output\\drawing.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    ResolutionSettings = new ResolutionSetting(72, 72),
                    VectorRasterizationOptions = new OdRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    }
                };

                image.Save(outputPath, pngOptions);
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
 * 1. When you need to display a CAD drawing on a website that only supports raster images, you can convert the DXF to a PNG with a white background and 72 DPI resolution.
 * 2. When generating printable reports that require consistent thumbnail size, converting DXF files to 72 DPI PNGs ensures uniform layout and readability.
 * 3. When building a document management system that stores DXF files but shows preview images, this code creates PNG previews with a clean white background.
 * 4. When exporting engineering designs to mobile applications that cannot render vector DXF files, the conversion to PNG at screen resolution provides fast, viewable graphics.
 * 5. When automating batch processing of CAD drawings for marketing brochures, converting each DXF to a white‑background PNG at 72 DPI guarantees a consistent look across all images.
 */
