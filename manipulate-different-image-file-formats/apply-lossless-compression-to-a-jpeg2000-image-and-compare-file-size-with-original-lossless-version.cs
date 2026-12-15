// HOW-TO: How To Apply Lossless Compression To JPEG2000 And Compare File Size In C# (Aspose.Imaging for .NET)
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
            string inputPath = Path.Combine(baseDir, "Input", "image.jp2");
            string outputPath = Path.Combine(baseDir, "Output", "compressed.jp2");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new Jpeg2000Options();
                image.Save(outputPath, options);
            }

            long originalSize = new FileInfo(inputPath).Length;
            long compressedSize = new FileInfo(outputPath).Length;

            Console.WriteLine($"Original size: {originalSize} bytes");
            Console.WriteLine($"Compressed size: {compressedSize} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to reduce the storage footprint of high‑resolution JPEG2000 images without losing any pixel data, such as archiving medical scans.
 * 2. When you want to compare the size of a losslessly compressed JPEG2000 file against the original to evaluate storage savings before bulk migration.
 * 3. When building a C# application that processes satellite imagery and must ensure the images remain lossless while minimizing download size.
 * 4. When creating a digital asset management system that stores JPEG2000 assets and requires automated size reporting for each compressed file.
 * 5. When optimizing a web service that serves JPEG2000 images and you need to verify that lossless compression does not degrade image quality while reducing bandwidth usage.
 */
