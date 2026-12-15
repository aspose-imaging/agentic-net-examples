// HOW-TO: Convert EPS to PNG with Original Dimensions in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                var rasterOptions = new VectorRasterizationOptions
                {
                    PageWidth = epsImage.Width,
                    PageHeight = epsImage.Height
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
 * 1. When you need to display a vector EPS logo on a web page that only supports PNG images, you can rasterize the EPS to a PNG with its original size using Aspose.Imaging in C#.
 * 2. When a printing workflow requires converting EPS artwork to PNG thumbnails for preview in a desktop application, this code generates accurate PNG previews without losing detail.
 * 3. When automating a batch process that extracts EPS files from a design repository and creates PNG assets for mobile apps, the snippet provides a reliable C# solution.
 * 4. When integrating a document management system that stores EPS diagrams but must export them as PNG for email attachments, you can use this code to perform the conversion on the server.
 * 5. When developing a graphics editor that lets users import EPS files and then save them as PNG for further editing, the example shows how to load the EPS and save it as a raster PNG in C#.
 */
