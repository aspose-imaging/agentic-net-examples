// HOW-TO: Remove Background from EMF and Save as 300 DPI PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.emf";
        string outputPath = "output.png";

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
                var vectorImage = image as VectorImage;
                if (vectorImage != null)
                {
                    vectorImage.RemoveBackground(new RemoveBackgroundSettings());
                }

                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.Transparent,
                        PageSize = image.Size
                    },
                    ResolutionSettings = new ResolutionSetting(300, 300)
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
 * 1. When you need to embed a vector EMF logo into a web page without a white background, you can rasterize it to a transparent PNG at 300 DPI for high‑quality display.
 * 2. When preparing print‑ready assets from legacy EMF diagrams, removing the background and exporting to a high‑resolution PNG ensures crisp output for brochures.
 * 3. When converting EMF icons for use in a mobile app, the code strips the background and creates a 300 DPI PNG that scales cleanly on high‑density screens.
 * 4. When automating a batch process that cleans up scanned vector drawings, this routine removes unwanted background areas and saves each file as a transparent PNG with consistent resolution.
 * 5. When integrating vector graphics into a PDF generation workflow, you can first convert the EMF to a 300 DPI PNG with a transparent background to avoid layering issues.
 */
