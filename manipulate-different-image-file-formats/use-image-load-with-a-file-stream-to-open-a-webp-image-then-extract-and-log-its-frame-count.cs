// HOW-TO: How to Load WebP Image from Stream and Get Frame Count in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.webp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(fs))
                {
                    WebPImage webp = image as WebPImage;
                    if (webp != null)
                    {
                        int frameCount = webp.Pages?.Length ?? 0;
                        Console.WriteLine($"Frame count: {frameCount}");
                    }
                    else
                    {
                        Console.Error.WriteLine("Loaded image is not a WebP image.");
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
 * 1. When you need to verify the number of frames in an animated WebP before processing or converting it.
 * 2. When building a server‑side service that validates uploaded WebP files and logs their animation length.
 * 3. When creating a batch tool that reads WebP images from disk streams to generate thumbnails only for multi‑frame files.
 * 4. When debugging image pipelines and you must confirm that a WebP file was correctly loaded as a WebPImage object.
 * 5. When implementing a content‑management workflow that rejects WebP assets with unexpected frame counts.
 */
