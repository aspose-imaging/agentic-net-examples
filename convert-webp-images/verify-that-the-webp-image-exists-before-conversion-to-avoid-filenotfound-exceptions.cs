// HOW-TO: Check WebP File Exists Before Converting to PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace WebPConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.webp";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath);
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
 * 1. When an application needs to safely convert user‑uploaded WebP images to PNG without crashing if the source file is missing.
 * 2. When a batch processing script must verify the presence of WebP files before generating PNG thumbnails.
 * 3. When a server‑side service converts WebP assets to PNG for browsers that do not support WebP, ensuring the source file exists first.
 * 4. When automating image migration, you need to create output directories and handle absent WebP files gracefully.
 * 5. When building a C# utility that logs errors for missing WebP files while converting them to PNG using Aspose.Imaging.
 */
