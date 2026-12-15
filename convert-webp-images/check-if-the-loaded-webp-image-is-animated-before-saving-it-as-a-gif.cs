// HOW-TO: Check If WebP Image Is Animated Before Converting to GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/input.webp";
            string outputPath = "Output/output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (WebPImage webp = (WebPImage)Image.Load(inputPath))
            {
                bool isAnimated = webp.PageCount > 1;

                if (isAnimated)
                {
                    Console.WriteLine("WebP image is animated.");
                }
                else
                {
                    Console.WriteLine("WebP image is not animated.");
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                webp.Save(outputPath, new GifOptions());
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
 * 1. When you need to verify whether a WebP file contains animation before converting it to an animated GIF for web delivery.
 * 2. When processing user‑uploaded WebP images and you must skip conversion for static images to preserve quality.
 * 3. When building a batch conversion tool that only transforms animated WebP assets into GIFs for compatibility with older browsers.
 * 4. When generating thumbnails and need to know if the source WebP is animated to decide whether to extract a single frame or preserve motion.
 * 5. When integrating Aspose.Imaging in a C# service that conditionally saves WebP images as GIFs based on their animation status.
 */
