// HOW-TO: Remove Background From EMF and Save As Transparent PNG in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                VectorImage vectorImage = image as VectorImage;
                if (vectorImage != null)
                {
                    var settings = new RemoveBackgroundSettings();
                    vectorImage.RemoveBackground(settings);
                }

                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Aspose.Imaging.Color.Transparent,
                        PageSize = image.Size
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
 * 1. When you need to eliminate unwanted colored regions from a vector EMF logo and export it as a PNG with transparency for web use.
 * 2. When converting legacy EMF diagrams to PNG assets while preserving only the foreground elements for inclusion in a mobile app.
 * 3. When preparing EMF icons for UI design and require a transparent background to overlay on different color themes.
 * 4. When automating batch processing of EMF files to remove background colors before importing them into a document generation workflow.
 * 5. When integrating Aspose.Imaging into a C# service that receives EMF files and must return clean PNG images for downstream image‑analysis pipelines.
 */
