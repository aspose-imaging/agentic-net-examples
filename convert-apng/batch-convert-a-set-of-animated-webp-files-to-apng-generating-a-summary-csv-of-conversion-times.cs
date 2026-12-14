// HOW-TO: Batch Convert Animated WebP Files to APNG with Timing CSV in C# (Aspose.Imaging for .NET)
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
using System.Diagnostics;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;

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
            List<string> csvLines = new List<string>();
            csvLines.Add("FileName,ConversionTimeMs");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".apng");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                Stopwatch sw = new Stopwatch();
                sw.Start();

                using (WebPImage webp = (WebPImage)Image.Load(inputPath))
                {
                    webp.Save(outputPath, new ApngOptions());
                }

                sw.Stop();
                csvLines.Add($"{fileName},{sw.ElapsedMilliseconds}");
            }

            string csvPath = Path.Combine(outputDirectory, "summary.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(csvPath));
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                foreach (string line in csvLines)
                {
                    writer.WriteLine(line);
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
 * 1. When you need to convert a large collection of animated WebP images to APNG for web animation compatibility while tracking how long each conversion takes.
 * 2. When you want to automate the processing of user‑uploaded WebP stickers into APNG format for a mobile app and generate a report of conversion performance.
 * 3. When you are preparing assets for an e‑learning platform that only supports APNG, and you need a quick way to batch‑convert and log processing times.
 * 4. When you are optimizing a CI/CD pipeline that transforms animated WebP assets into APNG and requires a CSV log for monitoring build duration.
 * 5. When you are building a desktop utility that migrates legacy animated WebP graphics to APNG and provides a summary file for auditing conversion speed.
 */
