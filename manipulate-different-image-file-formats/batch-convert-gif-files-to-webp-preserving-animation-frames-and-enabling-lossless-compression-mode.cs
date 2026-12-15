// HOW-TO: Batch Convert Animated GIFs to Lossless WebP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;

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

            string[] files = Directory.GetFiles(inputDirectory, "*.gif");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".webp");
                string outputDir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrWhiteSpace(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                using (GifImage gif = (GifImage)Aspose.Imaging.Image.Load(inputPath))
                {
                    var options = new WebPOptions
                    {
                        Lossless = true
                    };
                    gif.Save(outputPath, options);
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
 * 1. When you need to shrink a collection of animated GIF advertisements for faster website loading while keeping every frame intact, you can batch convert them to lossless WebP using C# and Aspose.Imaging.
 * 2. When preparing assets for a mobile app that requires high‑quality animation with minimal file size, this code lets you transform multiple GIF stickers into lossless WebP files in one run.
 * 3. When automating a content pipeline that receives user‑uploaded GIFs and must store them in a modern, web‑friendly format, the script converts all incoming GIFs to lossless WebP without losing animation.
 * 4. When migrating an e‑learning platform’s animated tutorials from GIF to WebP to reduce bandwidth costs, the code processes the entire tutorial folder and preserves each animation frame.
 * 5. When building a CI/CD step that validates image assets and ensures they are stored as lossless WebP for consistent visual quality, this C# batch conversion handles the conversion automatically.
 */
