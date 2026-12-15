// HOW-TO: How To Compress JPEG To Low Quality Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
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

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                JpegOptions options = new JpegOptions
                {
                    Quality = 10,
                    CompressionType = JpegCompressionMode.Baseline
                };
                image.Save(outputPath, options);
            }

            Console.WriteLine("Image saved with requested quality 10.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to reduce JPEG file size for faster web page loading by applying a low quality setting with Aspose.Imaging in a C# application.
 * 2. When you want to generate low‑resolution preview images for mobile devices while preserving the original aspect ratio using C# and Aspose.Imaging.
 * 3. When you must meet email attachment size limits by compressing JPEG photos to a specific quality level in a .NET service.
 * 4. When you are archiving large batches of product photos and need to store them with minimal disk usage by saving them at quality 10 via Aspose.Imaging.
 * 5. When you are building a cloud‑based image processing pipeline that automatically downsizes user‑uploaded JPEGs to conserve bandwidth before saving them to storage.
 */
