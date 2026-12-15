// HOW-TO: Measure WebP to GIF Conversion Time and Log Performance in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Diagnostics;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace WebPToGifConverter
{
    class Program
    {
        static void Main()
        {
            // Hardcoded input and output directories
            string inputDirectory = "input";
            string outputDirectory = "output";

            try
            {
                // Get all WebP files in the input directory (including subfolders)
                string[] webpFiles = Directory.GetFiles(inputDirectory, "*.webp", SearchOption.AllDirectories);

                foreach (string inputPath in webpFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    // Determine relative path and corresponding output path with .gif extension
                    string relativePath = Path.GetRelativePath(inputDirectory, inputPath);
                    string outputPath = Path.Combine(outputDirectory, Path.ChangeExtension(relativePath, ".gif"));

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Measure conversion time
                    Stopwatch sw = Stopwatch.StartNew();

                    using (Image image = Image.Load(inputPath))
                    {
                        image.Save(outputPath, new GifOptions());
                    }

                    sw.Stop();

                    // Log performance metric
                    Console.WriteLine($"Converted \"{inputPath}\" to \"{outputPath}\" in {sw.ElapsedMilliseconds} ms");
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
 * 1. When you need to batch‑convert a large collection of WebP images to GIFs and track the time each conversion takes for performance tuning.
 * 2. When optimizing an image processing pipeline you must log the conversion latency of each WebP file to GIF to identify bottlenecks.
 * 3. When deploying a service that handles user‑uploaded WebP files, you can use this code to measure and record processing time for each file.
 * 4. When comparing different image‑conversion libraries, you can benchmark Aspose.Imaging’s WebP‑to‑GIF speed by logging the elapsed milliseconds.
 * 5. When generating GIF previews from WebP assets on a server, you may need to ensure the conversion completes within acceptable time limits and record the metrics for monitoring.
 */
