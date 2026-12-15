// HOW-TO: Save BMP As PNG With Maximum Lossless Compression In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        string inputPath = "input.bmp";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    CompressionLevel = 9 // maximum lossless compression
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
 * 1. When you need to archive legacy BMP graphics in a space‑efficient, lossless PNG format for long‑term storage.
 * 2. When a document management system requires uploaded images to be stored as PNG with the highest lossless compression to reduce disk usage.
 * 3. When converting scanned bitmap files to PNG before sending them over a network, ensuring no quality loss while minimizing file size.
 * 4. When building a backup utility that normalizes various bitmap sources into a single PNG archive with maximum compression using Aspose.Imaging for .NET.
 * 5. When preparing images for compliance‑driven records that must retain original pixel data but be stored in a widely supported, compressed PNG container.
 */
