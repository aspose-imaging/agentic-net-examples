// HOW-TO: Deskew Multiple GIFs and Combine into Animated GIF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input GIF paths
            string inputPath1 = "input1.gif";
            string inputPath2 = "input2.gif";
            string inputPath3 = "input3.gif";

            // Hardcoded output GIF path
            string outputPath = "output.gif";

            // Validate input files
            if (!File.Exists(inputPath1))
            {
                Console.Error.WriteLine($"File not found: {inputPath1}");
                return;
            }
            if (!File.Exists(inputPath2))
            {
                Console.Error.WriteLine($"File not found: {inputPath2}");
                return;
            }
            if (!File.Exists(inputPath3))
            {
                Console.Error.WriteLine($"File not found: {inputPath3}");
                return;
            }

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Collect input paths
            List<string> inputPaths = new List<string> { inputPath1, inputPath2, inputPath3 };

            // Determine canvas size (max width and max height among inputs)
            int maxWidth = 0;
            int maxHeight = 0;

            foreach (string path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    img.NormalizeAngle(false, Color.White);
                    if (img.Width > maxWidth) maxWidth = img.Width;
                    if (img.Height > maxHeight) maxHeight = img.Height;
                }
            }

            // Create output GIF canvas
            Source outSource = new FileCreateSource(outputPath, false);
            GifOptions gifOptions = new GifOptions() { Source = outSource };
            using (GifImage gifCanvas = (GifImage)Image.Create(gifOptions, maxWidth, maxHeight))
            {
                foreach (string path in inputPaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        img.NormalizeAngle(false, Color.White);
                        GifFrameBlock frame = new GifFrameBlock(img);
                        frame.FrameTime = 100;
                        gifCanvas.AddPage(frame);
                    }
                }

                // Save the animated GIF (bound image)
                gifCanvas.Save();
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
 * 1. When you need to correct rotation in scanned GIF frames before creating a looping animation for a web banner.
 * 2. When you have a series of user‑uploaded GIF screenshots that are slightly tilted and must be aligned and merged into a single animated GIF for reporting.
 * 3. When generating an animated GIF from camera‑captured GIF clips that require automatic deskewing to ensure consistent orientation across all frames.
 * 4. When building a C# application that consolidates multiple GIF assets into an animated sequence while normalizing their angles to avoid jitter in the final animation.
 * 5. When processing GIF images extracted from PDFs, deskewing each page image and stitching them together into an animated GIF for easy preview.
 */
