// HOW-TO: Recover Corrupt TIFF Image with Consistent Recovery Mode in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ProgressManagement;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output\\recovered.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new LoadOptions
            {
                DataRecoveryMode = DataRecoveryMode.ConsistentRecover,
                ProgressEventHandler = delegate (ProgressEventHandlerInfo info)
                {
                    Console.WriteLine($"Load {info.EventType}: {info.Value}/{info.MaxValue}");
                }
            };

            using (TiffImage image = (TiffImage)Image.Load(inputPath, loadOptions))
            {
                Console.WriteLine("TIFF image loaded successfully.");

                var saveOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    ProgressEventHandler = delegate (ProgressEventHandlerInfo info)
                    {
                        Console.WriteLine($"Save {info.EventType}: {info.Value}/{info.MaxValue}");
                    }
                };

                image.Save(outputPath, saveOptions);
                Console.WriteLine($"Recovered TIFF saved to: {outputPath}");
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
 * 1. When a TIFF file is partially damaged and you need to reconstruct missing frames while monitoring load progress.
 * 2. When an application must automatically repair corrupted multi‑page TIFF documents before further processing.
 * 3. When you want to log each step of loading and saving a TIFF to diagnose image integrity issues.
 * 4. When you need to save a recovered TIFF to a specific folder after ensuring the source file exists.
 * 5. When building a .NET service that handles batch recovery of TIFF images and requires robust error handling for missing files.
 */
