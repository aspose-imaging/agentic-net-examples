// HOW-TO: Extract GIF Frames to PNG and Log Transparency Status in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/animation.gif";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                int frameIndex = 0;
                foreach (var block in gif.Blocks)
                {
                    if (block is GifFrameBlock frameBlock)
                    {
                        using (RasterImage frameImage = (RasterImage)frameBlock)
                        {
                            string pngPath = Path.Combine(outputDirectory, $"frame_{frameIndex}.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
                            frameImage.Save(pngPath, new PngOptions());

                            using (RasterImage savedPng = (RasterImage)Image.Load(pngPath))
                            {
                                bool hasTransparency = savedPng.HasTransparentColor;
                                Console.WriteLine($"Frame {frameIndex}: Transparent = {hasTransparency}");
                            }
                        }
                        frameIndex++;
                    }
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
 * 1. When you need to verify whether each frame of an animated GIF contains transparent pixels after converting to PNG for quality assurance.
 * 2. When you are building an automated pipeline that extracts GIF frames, saves them as PNGs, and records transparency information for downstream processing.
 * 3. When you must generate a report of transparency presence in each frame to ensure compliance with a design system that forbids opaque images.
 * 4. When you are debugging visual artifacts in a web application and need to confirm that frame conversion preserved transparency.
 * 5. When you are preparing assets for a game engine that requires PNG sprites with known transparency flags for proper rendering.
 */
