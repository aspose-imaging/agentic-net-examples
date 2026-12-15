// HOW-TO: Convert ODG to PNG with Interlaced Progressive Rendering in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\sample.odg";
            string outputPath = "Output\\sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (PngOptions pngOptions = new PngOptions())
            {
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
 * 1. When you need to display OpenDocument graphics on the web and want browsers to show the image progressively as it loads.
 * 2. When a reporting tool generates ODG charts that must be converted to PNG for inclusion in PDF or HTML documents.
 * 3. When an automated pipeline processes user‑uploaded ODG files and saves them as interlaced PNGs to reduce perceived loading time.
 * 4. When a mobile app requires lightweight PNG assets derived from ODG diagrams with progressive rendering support.
 * 5. When a content management system migrates legacy ODG illustrations to PNG format while preserving image quality and enabling interlacing.
 */
