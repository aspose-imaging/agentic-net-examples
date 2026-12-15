// HOW-TO: Convert Animated WebP to Infinite Loop GIF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var gifOptions = new GifOptions
                {
                    LoopCount = 0 // infinite loop
                };
                image.Save(outputPath, gifOptions);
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
 * 1. When you need to embed an animated WebP in a website that only supports GIFs and want it to play continuously without stopping.
 * 2. When creating a slideshow or digital signage where the animation must repeat forever after converting from WebP to GIF using C#.
 * 3. When developing a mobile app that requires an endlessly looping GIF for a loading indicator, and the source assets are stored as animated WebP files.
 * 4. When processing user‑uploaded animated WebP files on a server and converting them to GIFs that automatically loop for social media sharing.
 * 5. When automating batch conversion of animated WebP assets to GIFs for game UI elements, ensuring each GIF has an infinite loop count set via Aspose.Imaging.
 */
