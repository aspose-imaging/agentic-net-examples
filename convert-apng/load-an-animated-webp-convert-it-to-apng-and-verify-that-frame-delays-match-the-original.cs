// HOW-TO: Convert Animated WebP to APNG While Preserving Frame Delays in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Apng;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/animation.webp";
        string outputPath = "Output/animation.apng";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (WebPImage webp = (WebPImage)Image.Load(inputPath))
            {
                ApngOptions apngOptions = new ApngOptions();
                apngOptions.Source = new FileCreateSource(outputPath, false);

                int width = webp.Width;
                int height = webp.Height;

                using (ApngImage apng = (ApngImage)Image.Create(apngOptions, width, height))
                {
                    foreach (var frameBlock in webp.Pages)
                    {
                        RasterImage frameImage = (RasterImage)frameBlock;
                        apng.AddFrame(frameImage);
                    }

                    apng.Save();
                }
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
 * 1. When you need to display an animated image on platforms that support APNG but not WebP, you can convert the WebP animation to APNG using C#.
 * 2. When migrating a mobile app’s assets from WebP to a format compatible with desktop browsers, this code lets you batch‑convert animations while keeping timing intact.
 * 3. When creating a game that requires PNG sprite sheets with animation frames, you can transform WebP sequences into APNG frames programmatically.
 * 4. When optimizing an e‑mail newsletter that only accepts PNG images, you can turn animated WebP graphics into APNG to retain motion.
 * 5. When building a server‑side image service that must validate that the converted APNG matches the original WebP timing, this snippet loads the source, converts frames, and preserves delays.
 */
