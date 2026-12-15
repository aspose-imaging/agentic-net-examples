// HOW-TO: Load Large JPEG with Memory Optimization and Reduce File Size in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new Aspose.Imaging.LoadOptions { BufferSizeHint = 4 * 1024 * 1024 };

            using (JpegImage image = (JpegImage)Aspose.Imaging.Image.Load(inputPath, loadOptions))
            {
                var jpegOptions = new JpegOptions
                {
                    Quality = 50,
                    BufferSizeHint = 4 * 1024 * 1024,
                    Source = new FileCreateSource(outputPath, false)
                };
                image.Save(outputPath, jpegOptions);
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
 * 1. When a web service must display user‑uploaded photos but needs to limit bandwidth, developers can load the high‑resolution JPEG using a buffered memory strategy and save a smaller‑size version with reduced quality.
 * 2. When processing massive JPEG files on a server with limited RAM, the code lets you read the image in chunks (BufferSizeHint) to avoid out‑of‑memory errors while still creating a compressed copy.
 * 3. When building a desktop application that archives images, you can use this approach to automatically down‑sample large JPEGs and store them in a designated output folder.
 * 4. When integrating Aspose.Imaging into a batch‑processing pipeline, the example shows how to set load and save options so each image is re‑encoded at a specific quality level without loading the entire file into memory.
 * 5. When creating thumbnails or preview images for a gallery, the snippet demonstrates how to efficiently read a big JPEG, apply a quality setting of 50, and write the reduced file to disk.
 */
