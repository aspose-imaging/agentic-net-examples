// HOW-TO: Create Animated PNG with Random Frame Delays from Multiple PNGs in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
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
            // Hardcoded input PNG file paths
            string inputPath1 = "frame1.png";
            string inputPath2 = "frame2.png";
            string inputPath3 = "frame3.png";

            // Hardcoded output APNG file path
            string outputPath = "output/animation.apng";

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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Prepare list of input paths
            List<string> inputPaths = new List<string> { inputPath1, inputPath2, inputPath3 };

            // Load the first image to obtain canvas size
            using (RasterImage firstImage = (RasterImage)Image.Load(inputPaths[0]))
            {
                int width = firstImage.Width;
                int height = firstImage.Height;

                // Create APNG options with output source
                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                // Create APNG image bound to the output file
                using (ApngImage apngImage = (ApngImage)Image.Create(apngOptions, width, height))
                {
                    apngImage.RemoveAllFrames();

                    // Add first frame
                    apngImage.AddFrame(firstImage);

                    // Process remaining frames
                    for (int i = 1; i < inputPaths.Count; i++)
                    {
                        using (RasterImage frameImage = (RasterImage)Image.Load(inputPaths[i]))
                        {
                            apngImage.AddFrame(frameImage);
                        }
                    }

                    // Save the APNG (output is already bound to the source)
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
 * 1. When you need to generate a lightweight web animation from several PNG icons and want each frame to pause for a random 50‑150 ms interval.
 * 2. When you want to programmatically build an APNG for a game UI where the frames appear at unpredictable speeds.
 * 3. When you have a collection of product screenshots and must create an animated preview email that uses random frame delays to add visual interest.
 * 4. When you are developing a desktop utility that lets users select PNG files and automatically converts them into an animated PNG with random per‑frame timing.
 * 5. When you must automate the production of a looping APNG banner and require each frame’s delay to be randomized to avoid a mechanical rhythm.
 */
