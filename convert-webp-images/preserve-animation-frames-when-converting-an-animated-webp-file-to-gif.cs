// HOW-TO: Convert Animated WebP to GIF While Preserving Frames in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;

namespace WebPToGifConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.webp";
                string outputPath = "output\\output.gif";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (WebPImage webpImage = (WebPImage)Image.Load(inputPath))
                {
                    GifOptions gifOptions = new GifOptions();
                    webpImage.Save(outputPath, gifOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to display an animated WebP on platforms that only support GIF, you can convert it while keeping the animation frames using C# and Aspose.Imaging.
 * 2. When a web application must generate lightweight GIF previews from user‑uploaded animated WebP files, this code provides a simple server‑side conversion.
 * 3. When migrating legacy assets from a mobile app that stores animations as WebP to a desktop product that uses GIF, the snippet preserves the original motion.
 * 4. When creating email newsletters that require animated GIFs but receive animated WebP from designers, you can automate the conversion in .NET.
 * 5. When building a batch processing tool to archive animated WebP files as universally compatible GIFs, this example shows how to load, convert, and save each file programmatically.
 */
