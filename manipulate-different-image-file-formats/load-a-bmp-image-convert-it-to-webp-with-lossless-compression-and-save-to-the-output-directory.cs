// HOW-TO: Convert BMP Image to Lossless WebP Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.bmp";
                string outputPath = "output/output.webp";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new WebPOptions
                    {
                        Lossless = true
                    };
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
 * 1. When you need to reduce the file size of legacy BMP graphics while preserving exact pixel data for web delivery, you can convert them to lossless WebP with Aspose.Imaging in C#.
 * 2. When a desktop application must batch‑process user‑uploaded BMP files and store them in a modern WebP format for faster loading in browsers, this code provides the conversion routine.
 * 3. When an automated build pipeline generates thumbnails from BMP assets and requires a lossless WebP output to maintain visual fidelity, the snippet handles loading, converting, and saving the images.
 * 4. When integrating image support into a C# service that receives BMP scans and needs to archive them efficiently without quality loss, the example shows how to use WebPOptions for lossless compression.
 * 5. When migrating a legacy asset library from BMP to WebP to improve storage costs while keeping original colors unchanged, this code demonstrates the necessary steps with Aspose.Imaging.
 */
