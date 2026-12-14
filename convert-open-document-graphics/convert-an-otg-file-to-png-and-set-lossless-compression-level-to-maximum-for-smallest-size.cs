// HOW-TO: Convert OTG to PNG with Maximum Lossless Compression in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.otg";
            string outputPath = "Output\\sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PngOptions options = new PngOptions
                {
                    PngCompressionLevel = PngCompressionLevel.ZipLevel9,
                    Source = new FileCreateSource(outputPath, false)
                })
                {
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
 * 1. When a CAD application exports drawings as OTG files and you need to embed them in a web page as small PNG images.
 * 2. When you are generating thumbnails for OTG assets and want the smallest possible lossless PNG size to reduce bandwidth.
 * 3. When an automated build pipeline processes design files and must convert OTG to PNG while preserving image quality with maximum compression.
 * 4. When you need to archive OTG graphics in a universally supported format without sacrificing detail, using Aspose.Imaging in C#.
 * 5. When a desktop utility converts user‑selected OTG files to PNG for printing or sharing, and you want the output files to be as compact as possible.
 */
