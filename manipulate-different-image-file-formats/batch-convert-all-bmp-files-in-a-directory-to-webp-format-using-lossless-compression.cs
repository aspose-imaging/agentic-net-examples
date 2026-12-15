// HOW-TO: Batch Convert BMP Images to Lossless WebP in C# (Aspose.Imaging for .NET)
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

namespace BatchConvertBmpToWebp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = @"C:\Images\Input";
                string outputDirectory = @"C:\Images\Output";

                Directory.CreateDirectory(outputDirectory);

                string[] bmpFiles = Directory.GetFiles(inputDirectory, "*.bmp", SearchOption.TopDirectoryOnly);
                foreach (string inputPath in bmpFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".webp";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        WebPOptions options = new WebPOptions
                        {
                            Lossless = true
                        };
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
 * 1. When you need to reduce the size of a large collection of BMP assets for faster web loading while preserving pixel‑perfect quality, you can batch convert them to lossless WebP using C# and Aspose.Imaging.
 * 2. When preparing game textures or UI graphics stored as BMP for deployment on bandwidth‑limited devices, converting the whole folder to WebP in a single run simplifies the workflow.
 * 3. When automating an image pipeline that archives legacy BMP files and stores them in a more storage‑efficient format, this code creates lossless WebP copies in an output directory.
 * 4. When integrating image optimization into a .NET backend service that processes user‑uploaded BMP files, the snippet shows how to convert each file to WebP on the fly.
 * 5. When migrating a legacy Windows application’s image resources from BMP to a modern web‑friendly format, the batch conversion script quickly updates all files without manual editing.
 */
