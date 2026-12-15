// HOW-TO: Convert BMP to WebP with 85 Quality and Verify 40% Size Reduction in C# (Aspose.Imaging for .NET)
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

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.bmp";
                string outputPath = "output.webp";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var options = new WebPOptions
                    {
                        Quality = 85
                    };
                    image.Save(outputPath, options);
                }

                long originalSize = new FileInfo(inputPath).Length;
                long newSize = new FileInfo(outputPath).Length;

                if (newSize <= originalSize * 0.6)
                {
                    Console.WriteLine("Size reduction verified.");
                }
                else
                {
                    Console.WriteLine("Size reduction not sufficient.");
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
 * 1. When a developer needs to shrink legacy BMP assets for faster web page loading by converting them to WebP at a controlled quality level.
 * 2. When an application must automatically re‑encode user‑uploaded BMP files to WebP while ensuring the new file is at least 40 % smaller to meet storage quotas.
 * 3. When a batch‑processing tool has to generate WebP thumbnails from BMP sources and confirm that the compression meets a predefined size‑reduction target.
 * 4. When a migration script replaces BMP images in a legacy system with WebP equivalents and validates the savings before committing changes.
 * 5. When a mobile app prepares images for offline use by converting BMP to WebP at 85 % quality and checking that the resulting file fits within limited device memory.
 */
