// HOW-TO: Batch Compress GIF Files and Log Size Differences in C# (Aspose.Imaging for .NET)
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

namespace BatchGifCompressor
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "input";
                string outputDirectory = "output";

                // Ensure the base output directory exists
                Directory.CreateDirectory(outputDirectory);

                string[] gifFiles = Directory.GetFiles(inputDirectory, "*.gif", SearchOption.AllDirectories);
                foreach (string inputPath in gifFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string relativePath = Path.GetRelativePath(inputDirectory, inputPath);
                    string outputPath = Path.Combine(outputDirectory, relativePath);
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    long originalSize = new FileInfo(inputPath).Length;

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new GifOptions();
                        image.Save(outputPath, options);
                    }

                    long compressedSize = new FileInfo(outputPath).Length;

                    Console.WriteLine($"{relativePath}: Original = {originalSize} bytes, Compressed = {compressedSize} bytes");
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
 * 1. When you need to reduce the storage footprint of a large collection of animated GIFs before uploading them to a web server.
 * 2. When you want to generate a performance report that compares original and compressed GIF sizes for optimization decisions.
 * 3. When you are automating the preparation of GIF assets for a mobile app that requires smaller file sizes.
 * 4. When you must preserve the folder hierarchy of GIF files while converting them to a more compact format using Aspose.Imaging.
 * 5. When you need to handle missing files gracefully and log size metrics during a batch image processing job in C#.
 */
