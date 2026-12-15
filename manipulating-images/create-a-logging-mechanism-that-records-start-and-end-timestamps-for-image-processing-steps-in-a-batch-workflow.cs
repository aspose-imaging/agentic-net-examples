// HOW-TO: Record Start and End Times for Batch Image Conversion in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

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

            string[] files = Directory.GetFiles(inputDirectory, "*.*");
            string logPath = Path.Combine(outputDirectory, "log.txt");
            using (var logWriter = new StreamWriter(logPath, true))
            {
                foreach (var inputPath in files)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    string fileName = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileName + ".png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    DateTime start = DateTime.Now;
                    logWriter.WriteLine($"{start:O} - Start processing {inputPath}");
                    Console.WriteLine($"Processing {inputPath}");

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new PngOptions();
                        image.Save(outputPath, options);
                    }

                    DateTime end = DateTime.Now;
                    logWriter.WriteLine($"{end:O} - End processing {inputPath}");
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
 * 1. When you need to audit how long each image takes to convert from various formats to PNG in a server‑side batch job.
 * 2. When you want to generate a simple text log that tracks which files were processed and when, to troubleshoot failures in an automated image pipeline.
 * 3. When you are building a command‑line utility that processes a folder of images and need timestamps for performance monitoring and reporting.
 * 4. When you must comply with regulatory or internal policies that require a record of processing timestamps for every file handled by your .NET application.
 * 5. When you are integrating Aspose.Imaging into a larger workflow and need to correlate image conversion steps with other system events using a shared log file.
 */
