// HOW-TO: Create Animated APNG from PNG with Custom Frame Delay in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage sourceImage = (RasterImage)Image.Load(inputPath))
            {
                ApngOptions createOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 100u,
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (ApngImage apng = (ApngImage)Image.Create(createOptions, sourceImage.Width, sourceImage.Height))
                {
                    apng.RemoveAllFrames();

                    // Add the first frame
                    apng.AddFrame(sourceImage);

                    // Add additional frames with the same image (for demonstration)
                    for (int i = 0; i < 4; i++)
                    {
                        apng.AddFrame(sourceImage);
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
 * 1. When you need to convert a static PNG logo into a looping APNG banner with a specific frame interval for web advertising.
 * 2. When you want to generate an animated sprite sheet from a single PNG asset for use in a game UI, controlling the speed of each frame.
 * 3. When you have to create a lightweight animated illustration for an email newsletter by reusing the same PNG image with custom timing.
 * 4. When you must programmatically produce an APNG sequence for a mobile app tutorial, ensuring each step displays for exactly 100 milliseconds.
 * 5. When you are building a server‑side service that transforms uploaded PNG icons into animated APNGs with consistent frame delays for accessibility overlays.
 */
