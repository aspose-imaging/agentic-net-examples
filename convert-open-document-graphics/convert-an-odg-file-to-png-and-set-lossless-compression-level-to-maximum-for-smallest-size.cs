// HOW-TO: Convert ODG to PNG With Maximum Lossless Compression In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.odg";
            string outputPath = "Output\\sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PngOptions options = new PngOptions
                {
                    PngCompressionLevel = PngCompressionLevel.ZipLevel9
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
 * 1. When you need to generate web‑ready PNG thumbnails from OpenDocument graphics while keeping the smallest possible file size.
 * 2. When an automated report generator must embed ODG diagrams into a PDF and requires PNG images with lossless compression.
 * 3. When a batch conversion tool processes a library of ODG illustrations for a mobile app that only supports PNG assets.
 * 4. When you want to archive ODG drawings as PNG files with maximum compression to save storage space on a server.
 * 5. When a CI/CD pipeline validates that ODG assets are correctly rendered as PNGs with optimal lossless compression before deployment.
 */
