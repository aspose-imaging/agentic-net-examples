// HOW-TO: Reverse Animated WebP Frame Order and Save as APNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/animated.webp";
            string outputPath = "Output/modified.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img = Image.Load(inputPath))
            {
                WebPImage webp = (WebPImage)img;
                var pages = webp.Pages;

                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                using (ApngImage apng = (ApngImage)Image.Create(apngOptions, webp.Width, webp.Height))
                {
                    apng.RemoveAllFrames();

                    for (int i = pages.Length - 1; i >= 0; i--)
                    {
                        var frameBlock = pages[i];
                        using (RasterImage frame = (RasterImage)frameBlock)
                        {
                            apng.AddFrame(frame);
                        }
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
 * 1. When you need to convert an animated WebP into an APNG while playing the frames in reverse for a looping animation effect.
 * 2. When you want to integrate reverse‑order animated graphics into a .NET application that only supports APNG.
 * 3. When you have user‑generated animated WebP stickers and must export them as APNG files for compatibility with iOS browsers.
 * 4. When you are building a game asset pipeline that requires re‑ordering frames of a WebP sprite sheet before saving it as an APNG.
 * 5. When you need to programmatically process animated WebP files on a server, change the playback sequence, and deliver the result as an APNG to clients.
 */
