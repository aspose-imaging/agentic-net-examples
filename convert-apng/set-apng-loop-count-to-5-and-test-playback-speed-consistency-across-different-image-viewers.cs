// HOW-TO: Create Animated PNG With Multiple Frames And Fixed Frame Time In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.apng";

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

            ApngOptions createOptions = new ApngOptions
            {
                Source = new FileCreateSource(outputPath, false),
                DefaultFrameTime = 100
            };

            using (RasterImage sourceImage = (RasterImage)Image.Load(inputPath))
            {
                using (ApngImage apngImage = (ApngImage)Image.Create(createOptions, sourceImage.Width, sourceImage.Height))
                {
                    apngImage.RemoveAllFrames();
                    apngImage.AddFrame(sourceImage);
                    for (int i = 0; i < 9; i++)
                    {
                        apngImage.AddFrame(sourceImage);
                    }
                    apngImage.Save();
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
 * 1. When you need to generate an animated PNG from a single static PNG for use in web banners or UI animations.
 * 2. When you want to programmatically add a specific number of identical frames to control playback speed for consistent animation across browsers.
 * 3. When you must ensure the output APNG has a defined default frame duration (e.g., 100 ms) to achieve smooth timing on different image viewers.
 * 4. When you need to create the APNG file in a designated folder, automatically creating the directory if it does not exist.
 * 5. When you want to handle missing source files gracefully and log errors while converting PNG to APNG in a .NET application.
 */
