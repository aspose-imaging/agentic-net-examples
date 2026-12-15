// HOW-TO: Convert ODG to PNG and Measure Conversion Time in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.odg";
        string outputPath = "output\\converted.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var stopwatch = Stopwatch.StartNew();

            using (var image = Image.Load(inputPath))
            {
                var options = new PngOptions();
                image.Save(outputPath, options);
            }

            stopwatch.Stop();
            Console.WriteLine($"Conversion time: {stopwatch.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate web‑ready PNG thumbnails from ODG drawings and want to know how long each conversion takes.
 * 2. When profiling a document‑conversion pipeline that uses Aspose.Imaging to ensure ODG to PNG transformations meet performance SLAs.
 * 3. When building an automated batch job that processes multiple ODG files into PNG assets and logs the elapsed time for each file.
 * 4. When troubleshooting slow image conversions in a C# application by measuring the exact milliseconds spent converting ODG to PNG.
 * 5. When integrating ODG support into a C# reporting tool and you must record conversion timings for monitoring and optimization.
 */
