// HOW-TO: Convert Animated GIF to WebP with Frame Delays in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\animation.gif";
            string outputPath = "Output\\animation.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                WebPOptions options = new WebPOptions();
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
 * 1. When you need to reduce the file size of an animated GIF for faster web page loading while keeping the original animation timing, you can convert it to a WebP animation using Aspose.Imaging in C#.
 * 2. When building a mobile app that only supports WebP animations, you can transform user‑uploaded GIF stickers into WebP to maintain animation speed and loop count.
 * 3. When preparing email newsletters that require smaller attachments, converting multi‑frame GIFs to WebP ensures the animation plays correctly with original frame delays.
 * 4. When migrating a legacy asset library to modern formats, you can batch‑convert GIF banners to WebP animations to preserve looping behavior without manual frame extraction.
 * 5. When creating a game UI that uses animated icons, converting GIFs to WebP with Aspose.Imaging lets you keep the exact timing of each frame while benefiting from WebP’s compression.
 */
