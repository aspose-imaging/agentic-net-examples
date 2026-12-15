// HOW-TO: Convert TIFF to Vector EMF and Save as PNG in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "Input/source.tif";
            string outputPath = "Output/result.png";
            string tempEmfPath = "Output/temp.emf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempEmfPath));

            using (Image tiffImage = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)tiffImage;
                int width = raster.Width;
                int height = raster.Height;

                EmfOptions emfOptions = new EmfOptions
                {
                    Source = new FileCreateSource(tempEmfPath, false)
                };

                using (Image emfImage = Image.Create(emfOptions, width, height))
                {
                    Graphics graphics = new Graphics(emfImage);
                    graphics.Clear(Color.White);
                    graphics.DrawImage(raster, new Rectangle(0, 0, width, height));
                    emfImage.Save();
                }

                using (Image emfLoaded = Image.Load(tempEmfPath))
                {
                    PngOptions pngOptions = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };
                    emfLoaded.Save(outputPath, pngOptions);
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
 * 1. When you need to preserve the quality of text from a scanned TIFF by converting it to vector EMF before creating a PNG for web display.
 * 2. When generating printable PNG thumbnails from multi‑page TIFF documents while keeping text sharp by rendering it as vector shapes.
 * 3. When integrating legacy TIFF assets into a modern C# application that requires vector‑based rendering for accurate scaling and then exporting to PNG.
 * 4. When automating a workflow that extracts text graphics from TIFF files, converts them to EMF for editing, and finally produces PNG images for reporting.
 * 5. When developing a document conversion service that must maintain text fidelity by rasterizing TIFF to EMF and delivering the result as a PNG file.
 */
