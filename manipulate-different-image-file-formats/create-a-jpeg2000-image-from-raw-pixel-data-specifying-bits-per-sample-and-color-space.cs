// HOW-TO: Create JPEG2000 Image From Raw RGB Bytes In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/rawpixels.bin";
        string outputPath = "Output/image.jp2";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            int width = 256;
            int height = 256;
            int pixelCount = width * height;

            byte[] rawData = File.ReadAllBytes(inputPath);
            if (rawData.Length < pixelCount * 3)
            {
                Console.Error.WriteLine("Insufficient raw data.");
                return;
            }

            int[] argbPixels = new int[pixelCount];
            for (int i = 0; i < pixelCount; i++)
            {
                int r = rawData[i * 3];
                int g = rawData[i * 3 + 1];
                int b = rawData[i * 3 + 2];
                argbPixels[i] = (255 << 24) | (r << 16) | (g << 8) | b;
            }

            var options = new Jpeg2000Options
            {
                Source = new FileCreateSource(outputPath, false)
            };

            using (var canvas = (Aspose.Imaging.FileFormats.Jpeg2000.Jpeg2000Image)Image.Create(options, width, height))
            {
                var rect = new Rectangle(0, 0, width, height);
                canvas.SaveArgb32Pixels(rect, argbPixels);
                canvas.Save();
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
 * 1. When you need to convert a binary sensor output of raw RGB pixels into a lossless JPEG2000 file for archival storage.
 * 2. When generating JPEG2000 thumbnails from raw image data received from a medical imaging device that provides pixel data without a container format.
 * 3. When building a server‑side service that receives raw pixel streams from a client and must store them as JPEG2000 for efficient web delivery.
 * 4. When creating a JPEG2000 asset from procedural graphics generated in memory without first writing an intermediate bitmap file.
 * 5. When integrating with legacy systems that output raw 24‑bit pixel arrays and you must produce a standards‑compliant JPEG2000 file for downstream processing.
 */
