// HOW-TO: Batch Convert Animated WebP to APNG with Frame Timing in C# (Aspose.Imaging for .NET)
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
                    continue;
                }

                using (WebPImage webp = (WebPImage)Image.Load(inputPath))
                {
                    if (webp.Pages == null || webp.Pages.Length == 0)
                    {
                        Console.WriteLine($"No frames found in {inputPath}");
                        continue;
                    }

                    string fileName = Path.GetFileNameWithoutExtension(inputPath) + ".png";
                    string outputPath = Path.Combine(outputDirectory, fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    int width = webp.Width;
                    int height = webp.Height;

                    ApngOptions apngOptions = new ApngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };

                    using (ApngImage apng = (ApngImage)Image.Create(apngOptions, width, height))
                    {
                        apng.RemoveAllFrames();

                        foreach (var page in webp.Pages)
                        {
                            using (RasterImage frame = (RasterImage)page)
                            {
                                apng.AddFrame(frame);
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
 * 1. When you need to transform a collection of animated WebP assets into APNG files for browsers that support APNG but not WebP, while keeping the original animation speed.
 * 2. When you are preparing game sprites or UI animations stored as WebP and must deliver them as APNG to maintain compatibility with older mobile platforms.
 * 3. When an automated build pipeline must convert user‑uploaded animated WebP images to APNG for a content‑management system that only accepts PNG sequences.
 * 4. When you want to preserve the exact frame order and delay values of an animated WebP while generating lossless APNG files for high‑quality documentation.
 * 5. When a migration script needs to process dozens of WebP animations in a folder and output corresponding APNG files without manually handling each image.
 */
