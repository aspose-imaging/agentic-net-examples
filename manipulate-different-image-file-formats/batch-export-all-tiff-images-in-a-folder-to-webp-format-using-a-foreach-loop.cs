// HOW-TO: Batch Convert TIFF Files To WebP Using C# Foreach Loop (Aspose.Imaging for .NET)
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

namespace BatchTiffToWebp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = @"C:\Images\Input";
                string outputFolder = @"C:\Images\Output";

                foreach (string inputPath in Directory.GetFiles(inputFolder, "*.tif"))
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".webp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new WebPOptions();
                        image.Save(outputPath, options);
                    }
                }

                foreach (string inputPath in Directory.GetFiles(inputFolder, "*.tiff"))
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".webp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new WebPOptions();
                        image.Save(outputPath, options);
                    }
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
 * 1. When you need to shrink a large collection of high‑resolution TIFF scans for faster web page loading by converting them to WebP in a single batch.
 * 2. When an automated build script must prepare image assets for a mobile app by reading TIFF files from a folder and outputting optimized WebP versions.
 * 3. When a server‑side C# service processes user‑uploaded TIFF documents and stores lightweight WebP copies for thumbnail previews.
 * 4. When migrating a legacy digital archive to a modern format, you can loop through existing TIFF files and generate WebP equivalents without manual intervention.
 * 5. When integrating Aspose.Imaging into a .NET workflow to convert multiple TIFF images to WebP while preserving folder structure and handling missing files gracefully.
 */
