// HOW-TO: Convert ODG to BMP with 150 DPI Resolution in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (BmpOptions options = new BmpOptions())
                {
                    options.ResolutionSettings = new ResolutionSetting(150, 150);
                    image.Save(outputPath, options);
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
 * 1. When you need to embed an OpenDocument graphic into a Windows application that only supports BMP files and requires a specific 150 DPI resolution for accurate sizing.
 * 2. When generating printable thumbnails from ODG diagrams and must control the DPI to match the target printer’s settings.
 * 3. When converting vector‑based ODG assets to raster BMP for legacy systems while preserving a defined resolution for consistent layout.
 * 4. When automating a batch process that extracts ODG illustrations from a document repository and saves them as BMP images at 150 DPI for use in reports.
 * 5. When creating a C# service that receives ODG uploads, converts them to BMP, and sets a custom DPI to ensure proper scaling in downstream image‑processing pipelines.
 */
