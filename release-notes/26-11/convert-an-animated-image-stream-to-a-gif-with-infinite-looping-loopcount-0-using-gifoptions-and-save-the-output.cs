// HOW-TO: Convert Animated APNG To Infinite Loop GIF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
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
            string inputPath = "input.apng";
            string outputPath = "output/output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var gifOptions = new GifOptions
                {
                    LoopCount = 0 // infinite looping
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
 * 1. When you need to display an animated image on a website that only supports GIFs and you want it to loop forever.
 * 2. When converting a sequence of frames from a source format like APNG into a single GIF file for email attachments that require looping animation.
 * 3. When generating a GIF from a stream in a server‑side C# service and you must ensure the animation repeats indefinitely for digital signage.
 * 4. When creating assets for a mobile app that expects GIFs with an infinite loop flag, and you have the source animation in another format.
 * 5. When automating batch processing of animated files to standardize them as GIFs with LoopCount = 0 for consistent playback across browsers.
 */
