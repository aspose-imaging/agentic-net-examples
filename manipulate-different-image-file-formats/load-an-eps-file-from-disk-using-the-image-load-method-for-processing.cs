// HOW-TO: Convert EPS to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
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
 * 1. When you need to display vector EPS artwork on a web page that only supports raster PNG images, this code loads the EPS and saves it as PNG.
 * 2. When you must batch‑convert EPS logos supplied by designers into PNG thumbnails for a mobile app, the example shows how to load each EPS and export it as PNG.
 * 3. When an automated build process has to generate PNG previews of EPS files for a content management system, this snippet demonstrates the required loading and saving steps.
 * 4. When you want to extract a high‑resolution PNG snapshot from an EPS file for printing or documentation purposes, the code provides a straightforward way to do it in C#.
 * 5. When a server‑side service receives EPS files and must store them as PNGs for downstream image processing, this example illustrates the necessary Aspose.Imaging operations.
 */
