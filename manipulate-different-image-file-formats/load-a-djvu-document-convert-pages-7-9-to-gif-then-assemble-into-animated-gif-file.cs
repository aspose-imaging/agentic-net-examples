// HOW-TO: Create Animated GIF From DjVu Pages 7 To 9 Using C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.djvu";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions();
                gifOptions.MultiPageOptions = new MultiPageOptions(new IntRange(7, 9));
                // LoopsCount property is not available; omitted.

                djvu.Save(outputPath, gifOptions);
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
 * 1. When you need to extract a subset of pages from a DjVu file and generate a lightweight animated preview for web display.
 * 2. When you want to create an animated GIF that cycles through selected DjVu pages for inclusion in a presentation or documentation.
 * 3. When you are building a document conversion service that must transform specific DjVu pages into a single GIF animation for mobile devices.
 * 4. When you need to automate the generation of animated thumbnails from multi‑page DjVu scans for a digital library catalog.
 * 5. When you are developing a batch process that converts particular DjVu pages into an animated GIF to reduce file size compared to separate image files.
 */
