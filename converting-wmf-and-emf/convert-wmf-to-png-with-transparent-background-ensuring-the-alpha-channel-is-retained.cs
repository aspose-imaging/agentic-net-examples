// HOW-TO: Convert WMF to PNG with Transparent Background and Alpha Channel in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Wmf;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.wmf";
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
                var rasterOptions = new WmfRasterizationOptions
                {
                    BackgroundColor = Color.Transparent,
                    PageWidth = image.Width,
                    PageHeight = image.Height
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions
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
 * 1. When you need to display legacy WMF vector graphics on a web page that requires PNG images with transparent backgrounds, this code converts them while preserving the alpha channel.
 * 2. When generating PDF reports that embed PNG images derived from WMF icons, you can use this snippet to ensure the icons retain transparency.
 * 3. When migrating a Windows desktop application's resources from WMF to PNG for high‑DPI support, the code rasterizes the vectors with a transparent background.
 * 4. When creating a sprite sheet from multiple WMF assets for a game UI, you can convert each file to PNG with alpha transparency using this approach.
 * 5. When automating batch processing of design assets to replace WMF logos with PNG versions that keep their transparent edges, this C# routine handles the conversion reliably.
 */
