// HOW-TO: Create 150x150 JPEG Thumbnails From BMP Files In C# (Aspose.Imaging for .NET)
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
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add BMP files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.bmp");

            foreach (var inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + "_thumb.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached)
                    {
                        image.CacheData();
                    }

                    int thumbWidth = 150;
                    int thumbHeight = 150;
                    image.Resize(thumbWidth, thumbHeight, ResizeType.NearestNeighbourResample);

                    using (JpegOptions options = new JpegOptions())
                    {
                        image.Save(outputPath, options);
                    }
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
 * 1. When building a web photo gallery that needs fast‑loading preview images from high‑resolution BMP assets, you can generate 150×150 JPEG thumbnails with this code.
 * 2. If an e‑commerce site stores product drawings as BMP files and wants to display small preview icons on category pages, the snippet resizes and converts them to lightweight JPEG thumbnails.
 * 3. For a desktop application that lets users browse a folder of BMP scans, creating uniform thumbnail previews improves UI responsiveness and reduces memory usage.
 * 4. When migrating legacy BMP artwork to a modern CMS, you can automatically produce web‑ready thumbnail versions for content editors using this C# routine.
 * 5. In a batch‑processing pipeline that archives scanned documents, generating fixed‑size JPEG thumbnails enables quick visual indexing without keeping the original BMP files in view.
 */
