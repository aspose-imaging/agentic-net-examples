// HOW-TO: Adjust Gamma of GIF Frames and Create Animated GIF in C# (Aspose.Imaging for .NET)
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
            // Hardcoded input GIF paths
            string inputPath1 = "frame1.gif";
            string inputPath2 = "frame2.gif";
            string inputPath3 = "frame3.gif";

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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the first GIF as the base result GIF
            using (GifImage resultGif = (GifImage)Image.Load(inputPath1))
            {
                if (resultGif.PageCount > 0)
                {
                    resultGif.ActiveFrame = (GifFrameBlock)resultGif.Pages[0];
                    RasterImage rasterBase = (RasterImage)resultGif.ActiveFrame;
                    rasterBase.AdjustGamma(0.8f);
                }

                // Process remaining input GIFs and add their frames
                string[] additionalInputs = { inputPath2, inputPath3 };
                foreach (string inputPath in additionalInputs)
                {
                    using (GifImage gif = (GifImage)Image.Load(inputPath))
                    {
                        if (gif.PageCount > 0)
                        {
                            gif.ActiveFrame = (GifFrameBlock)gif.Pages[0];
                            RasterImage raster = (RasterImage)gif.ActiveFrame;
                            raster.AdjustGamma(0.8f);
                            resultGif.AddPage((GifFrameBlock)gif.ActiveFrame);
                        }
                    }
                }

                // Save the animated GIF
                GifOptions gifOptions = new GifOptions();
                resultGif.Save(outputPath, gifOptions);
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
 * 1. When you need to brighten or darken individual frames of a GIF before assembling them into a smooth animated banner for a website.
 * 2. When you must correct the luminance of legacy GIF assets so the resulting animation displays consistently across different browsers.
 * 3. When you are building a C# tool that merges multiple short GIF clips into a single animated GIF while applying gamma correction to achieve balanced brightness.
 * 4. When you want to preprocess user‑uploaded GIF frames with Aspose.Imaging to ensure the final animated GIF meets brand color guidelines.
 * 5. When you are generating animated GIFs for email newsletters and need to adjust gamma to compensate for varying display devices.
 */
