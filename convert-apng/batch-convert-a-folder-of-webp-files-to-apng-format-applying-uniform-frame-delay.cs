// HOW-TO: Batch Convert WebP Images to APNG with Fixed Frame Delay in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.webp");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".apng");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (WebPImage webp = (WebPImage)Image.Load(inputPath))
                {
                    ApngOptions apngOptions = new ApngOptions
                    {
                        Source = new FileCreateSource(outputPath, false),
                        DefaultFrameTime = 100,
                        ColorType = PngColorType.TruecolorWithAlpha
                    };

                    using (ApngImage apng = (ApngImage)Image.Create(apngOptions, webp.Width, webp.Height))
                    {
                        foreach (var page in webp.Pages)
                        {
                            if (page is WebPFrameBlock frameBlock)
                            {
                                using (RasterImage frame = (RasterImage)frameBlock)
                                {
                                    apng.AddFrame(frame);
                                }
                            }
                        }

                        apng.Save();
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
 * 1. When you need to transform a collection of animated WebP assets into APNG files for browsers that only support PNG animation, while ensuring each frame displays for the same duration.
 * 2. When a game developer wants to preprocess sprite animations stored as WebP into APNG format with a uniform frame time before packaging them into the game assets pipeline.
 * 3. When an e‑learning platform must convert user‑uploaded WebP tutorials into APNGs to embed them in HTML5 slides, guaranteeing consistent playback speed across all slides.
 * 4. When a marketing team automates the generation of APNG banners from a folder of WebP designs, applying a fixed delay to keep the animation timing identical for all banners.
 * 5. When a CI/CD build script needs to batch‑convert WebP icons to APNG with a set frame delay to meet a client’s specification for animated UI elements.
 */
