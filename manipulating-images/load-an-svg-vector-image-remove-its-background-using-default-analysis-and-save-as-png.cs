// HOW-TO: Remove Background From SVG and Save As PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        string inputPath = "input\\image.svg";
        string outputPath = "output\\image.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (SvgImage image = (SvgImage)Image.Load(inputPath))
            {
                image.RemoveBackground();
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
 * 1. When you need to strip the white or colored background from a vector logo stored as SVG before embedding it into a web page that only supports PNG images.
 * 2. When an e‑commerce platform must convert vendor‑provided SVG product illustrations to transparent PNG thumbnails for faster loading.
 * 3. When a reporting tool generates charts as SVG and you want to produce PNG assets with no background for inclusion in PDF reports.
 * 4. When a mobile app requires PNG icons with transparent backgrounds derived from designer‑supplied SVG files.
 * 5. When automating batch processing of SVG assets to create PNG assets with removed backgrounds for use in email newsletters.
 */
