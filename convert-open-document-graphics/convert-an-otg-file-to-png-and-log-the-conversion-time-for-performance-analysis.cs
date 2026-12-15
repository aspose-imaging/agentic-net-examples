// HOW-TO: Convert OTG to PNG and Measure Conversion Time in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Diagnostics;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.otg";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Stopwatch stopwatch = Stopwatch.StartNew();

            using (Image image = Image.Load(inputPath))
            {
                var options = new PngOptions();
                image.Save(outputPath, options);
            }

            stopwatch.Stop();
            Console.WriteLine($"Conversion completed in {stopwatch.Elapsed.TotalMilliseconds} ms.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑process OTG vector graphics from a design tool and store them as PNG thumbnails for web preview while tracking performance.
 * 2. When you want to integrate OTG to PNG conversion into a C# backend service and log the elapsed milliseconds for monitoring scalability.
 * 3. When you are migrating legacy OTG assets to a PNG format for compatibility with image libraries and need to benchmark the conversion speed.
 * 4. When you develop a desktop utility that converts user‑selected OTG files to PNG and displays the conversion time to help users understand processing overhead.
 * 5. When you automate image preparation in a CI pipeline, converting OTG files to PNG and recording the time taken to ensure build time stays within limits.
 */
