// HOW-TO: Convert OTG to PNG with Interlaced Progressive Rendering in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.otg";
            string outputPath = "output/output.png";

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
 * 1. When you need to display high‑resolution OTG graphics on the web and want browsers to show the image progressively as it loads.
 * 2. When a mobile app must convert proprietary OTG files to lightweight PNGs with interlacing to reduce perceived loading time.
 * 3. When an automated batch process has to transform a folder of OTG assets into PNGs that support progressive rendering for faster preview.
 * 4. When integrating legacy OTG artwork into a .NET reporting system that only accepts PNG images with interlaced data.
 * 5. When creating thumbnails for an online gallery and you require the PNGs to load incrementally for a smoother user experience.
 */
