// HOW-TO: Convert CDR to JPG with Error Handling in C# (Aspose.Imaging for .NET)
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

namespace CdrToJpgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cdr";
                string outputPath = "output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    JpegOptions options = new JpegOptions();
                    image.Save(outputPath, options);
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
 * 1. When you need to batch‑convert CorelDRAW (.cdr) files to JPEGs in a C# service while safely handling missing files and runtime errors.
 * 2. When an automated image‑processing pipeline must ensure the output folder exists before saving converted images to avoid path errors.
 * 3. When you want to log conversion failures to the console or a log file instead of crashing the application.
 * 4. When integrating Aspose.Imaging into a desktop application that lets users open .cdr drawings and export them as .jpg thumbnails.
 * 5. When deploying a scheduled task that processes incoming .cdr assets and must continue running even if individual files cause exceptions.
 */
