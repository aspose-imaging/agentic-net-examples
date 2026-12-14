// HOW-TO: Set Custom Frame Delay for APNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.png";
                string outputPath = "output\\result.apng";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputDir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrWhiteSpace(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                using (RasterImage source = (RasterImage)Image.Load(inputPath))
                {
                    ApngOptions options = new ApngOptions
                    {
                        Source = new FileCreateSource(outputPath, false),
                        DefaultFrameTime = 200
                    };

                    using (ApngImage apng = (ApngImage)Image.Create(options, source.Width, source.Height))
                    {
                        apng.RemoveAllFrames();
                        apng.AddFrame(source);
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to create an animated PNG with a specific frame duration for web UI animations using C# and Aspose.Imaging.
 * 2. When you must generate a single‑frame APNG from an existing PNG while controlling the playback speed for mobile app assets.
 * 3. When you are building a server‑side image service that outputs APNG files with a custom delay to synchronize with audio tracks.
 * 4. When you want to programmatically set the default frame time of an APNG before saving to ensure consistent animation timing across browsers.
 * 5. When you need to automate the creation of APNGs with precise timing parameters as part of a batch image processing pipeline in .NET.
 */
