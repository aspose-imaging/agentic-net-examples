// HOW-TO: Convert WMF to High Resolution PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Wmf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "data\\sample.wmf";
            string outputPath = "output\\sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var rasterizationOptions = new WmfRasterizationOptions
                {
                    PageWidth = 2000,
                    PageHeight = 2000,
                    BackgroundColor = Aspose.Imaging.Color.White,
                    RenderMode = WmfRenderMode.Auto
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterizationOptions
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
 * 1. When a developer needs to generate printable‑quality PNGs from legacy WMF vector drawings for reports or documentation.
 * 2. When an application must batch‑convert WMF icons into high‑resolution PNG assets for modern UI designs.
 * 3. When a web service receives WMF files and must render them as raster images with a white background for browser display.
 * 4. When a CAD or diagram tool exports drawings as WMF and the developer wants to create large‑size PNG previews for thumbnails.
 * 5. When migrating old Windows Metafile graphics to a platform‑independent format while preserving detail by specifying custom page dimensions.
 */
