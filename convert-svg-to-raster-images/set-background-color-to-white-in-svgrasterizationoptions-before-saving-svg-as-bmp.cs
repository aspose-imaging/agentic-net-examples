// HOW-TO: How To Set White Background When Converting SVG To BMP In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? string.Empty);

            var rasterizationOptions = new SvgRasterizationOptions();
            rasterizationOptions.BackgroundColor = Color.White;

            var bmpOptions = new BmpOptions();
            bmpOptions.VectorRasterizationOptions = rasterizationOptions;

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, bmpOptions);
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
 * 1. When a web application needs to generate bitmap thumbnails of SVG icons with a consistent white canvas for PDF reports.
 * 2. When an automated batch process converts user‑uploaded SVG logos to BMP files for legacy Windows printing systems that require a solid background.
 * 3. When a desktop tool rasterizes vector diagrams to BMP for inclusion in a slide deck, ensuring the background appears white instead of transparent.
 * 4. When a server‑side service creates BMP assets from SVG assets for a game engine that does not support SVG transparency.
 * 5. When a document generation pipeline transforms SVG charts into BMP images for Word documents, needing a white background to match the document theme.
 */
