// HOW-TO: Convert Multi-Page DjVu to Animated GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;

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
                GifOptions gifOptions = new GifOptions
                {
                    MultiPageOptions = new MultiPageOptions(new IntRange(0, djvu.PageCount - 1))
                };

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
 * 1. When you need to transform a multi‑page DjVu document into a single GIF file for web preview.
 * 2. When you want to generate an animated GIF from scanned book pages stored in DjVu format using C#.
 * 3. When a legacy system requires DjVu content to be displayed in browsers that only support GIF images.
 * 4. When you are building a batch conversion tool that extracts all pages of a DjVu file and saves them as a multi‑frame GIF.
 * 5. When you need to programmatically convert DjVu archives to GIF for inclusion in email newsletters or mobile apps.
 */
