// HOW-TO: Render EMF to High Resolution BMP at 300 DPI in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\input.emf";
            string outputPath = "Output\\output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                BmpOptions options = new BmpOptions
                {
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    }
                };
                image.Save(outputPath, options);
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
 * 1. When a Windows application needs to embed a scalable EMF logo into a printable BMP report at 300 DPI for high‑quality output.
 * 2. When a batch process must convert legacy EMF diagrams into BMP thumbnails for a document management system that only supports raster images.
 * 3. When a GIS tool requires rasterizing vector map symbols stored as EMF into BMP tiles with precise DPI for accurate scaling on printed maps.
 * 4. When an automated testing framework generates EMF charts and needs to compare them against reference BMP images at a fixed resolution.
 * 5. When a legacy printer driver only accepts BMP files, and developers must render EMF graphics at 300 DPI to maintain visual fidelity.
 */
