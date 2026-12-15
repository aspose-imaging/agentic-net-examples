// HOW-TO: Apply Gaussian Blur to EMF and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
                outputDir = ".";
            Directory.CreateDirectory(outputDir);

            using (Aspose.Imaging.Image emfImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int width = emfImage.Width;
                int height = emfImage.Height;

                PngOptions pngOptions = new PngOptions();

                using (Aspose.Imaging.FileFormats.Png.PngImage canvas = (Aspose.Imaging.FileFormats.Png.PngImage)Aspose.Imaging.Image.Create(pngOptions, width, height))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(canvas);
                    graphics.DrawImage(emfImage, new Aspose.Imaging.Rectangle(0, 0, width, height));

                    var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 5);
                    canvas.Filter(canvas.Bounds, blurOptions);

                    canvas.Save(outputPath, pngOptions);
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
 * 1. When you need to soften vector graphics from a Windows Metafile before embedding them in a web page as a PNG.
 * 2. When converting legacy EMF diagrams to raster PNGs with a consistent blur effect for a printed report.
 * 3. When generating blurred thumbnails of EMF icons for a UI that requires PNG format.
 * 4. When preprocessing EMF assets with a Gaussian blur to reduce visual noise before applying further image analysis in C#.
 * 5. When automating batch processing of EMF files to PNG with a fixed blur radius using Aspose.Imaging in a .NET application.
 */
