// HOW-TO: Convert EPS to High Resolution PNG with Scaling in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input/input.eps";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.FileFormats.Eps.EpsImage epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                double scale = 2.0;
                var rasterOptions = new VectorRasterizationOptions
                {
                    PageWidth = (int)(epsImage.Width * scale),
                    PageHeight = (int)(epsImage.Height * scale)
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };

                epsImage.Save(outputPath, pngOptions);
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
 * 1. When you need to embed a vector EPS logo into a web page that only supports PNG, you can rasterize and upscale it to a crisp high‑resolution PNG using C#.
 * 2. When preparing print‑ready assets, developers can convert EPS illustrations to PNG at double size to ensure sufficient DPI for large format printing.
 * 3. When a desktop application must display EPS diagrams on screens with limited vector support, this code renders them as scaled PNG images on the fly.
 * 4. When automating a workflow that extracts EPS artwork from a design repository and creates high‑resolution PNG thumbnails for preview galleries, the method provides a single‑step conversion.
 * 5. When integrating with a reporting system that accepts only PNG files, you can programmatically transform EPS charts into larger PNGs to maintain visual quality in generated reports.
 */
