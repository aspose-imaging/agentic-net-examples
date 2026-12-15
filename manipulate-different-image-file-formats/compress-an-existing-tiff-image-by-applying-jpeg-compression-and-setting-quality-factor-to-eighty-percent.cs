// HOW-TO: Compress TIFF to JPEG with 80% Quality Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.tif";
            string outputPath = "Output/compressed.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var jpegOptions = new JpegOptions { Quality = 80 };
                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to reduce the file size of high‑resolution TIFF scans for faster web delivery by converting them to JPEG with a specific quality setting.
 * 2. When a document‑management system stores images as TIFF but downstream applications require compressed JPEGs for preview thumbnails.
 * 3. When you are building a batch‑processing tool that archives legacy TIFF files while preserving acceptable visual quality by applying 80 % JPEG compression.
 * 4. When you must generate smaller image assets for mobile apps from large TIFF source files without manually adjusting compression parameters.
 * 5. When an automated workflow converts scanned medical images from TIFF to JPEG to meet storage quota limits while keeping diagnostic detail.
 */
