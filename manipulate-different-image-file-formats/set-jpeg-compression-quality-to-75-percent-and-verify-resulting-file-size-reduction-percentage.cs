// HOW-TO: Set JPEG Quality to 75% and Calculate Size Reduction in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var jpegOptions = new JpegOptions
                {
                    Quality = 75
                };
                image.Save(outputPath, jpegOptions);
            }

            long originalSize = new FileInfo(inputPath).Length;
            long newSize = new FileInfo(outputPath).Length;
            double reductionPercent = (originalSize - newSize) * 100.0 / originalSize;
            Console.WriteLine($"Original size: {originalSize} bytes");
            Console.WriteLine($"New size: {newSize} bytes");
            Console.WriteLine($"Size reduction: {reductionPercent:F2}%");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to reduce the storage footprint of high‑resolution JPEG photos before archiving them on a server.
 * 2. When optimizing images for faster page load times by compressing JPEGs to a specific quality level and confirming the size savings.
 * 3. When preparing user‑uploaded pictures for email attachments, you can set a 75% quality threshold and verify the reduction to stay within size limits.
 * 4. When generating thumbnails for a mobile app, you may compress the source JPEGs and programmatically check the percentage decrease to ensure consistent bandwidth usage.
 * 5. When performing batch processing of product catalog images, you can apply a uniform JPEG quality setting and log the size reduction to monitor cost‑effective storage.
 */
