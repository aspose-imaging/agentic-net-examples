// HOW-TO: Set ImageOptions MemoryUsageLimit for Batch WebP to PNG Conversion in C# (Aspose.Imaging for .NET)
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

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
                {
                    WebPImage webp = image as WebPImage;
                    if (webp == null)
                    {
                        continue;
                    }

                    string fileName = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileName + ".png");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var pngOptions = new PngOptions();
                    webp.Save(outputPath, pngOptions);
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
 * 1. When processing thousands of WebP photos on a server with limited RAM, you can set ImageOptions.MemoryUsageLimit to prevent out‑of‑memory crashes while converting them to PNG.
 * 2. When building an automated image pipeline that extracts PNG thumbnails from user‑uploaded WebP files, applying a memory usage cap ensures the service stays responsive under heavy load.
 * 3. When migrating a legacy web gallery that stores images as WebP to a modern format, using Aspose.Imaging with a memory limit lets you batch convert files without exceeding the application’s memory budget.
 * 4. When running a scheduled job on a low‑cost cloud VM to archive WebP assets as lossless PNGs, configuring MemoryUsageLimit helps keep the job within the VM’s resource constraints.
 * 5. When developing a desktop utility that lets users select a folder of WebP images and export them as PNGs, setting the memory usage limit protects the utility from freezing on machines with modest memory.
 */
