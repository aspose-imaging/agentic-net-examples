// HOW-TO: Create Animated WebP from Multiple BMP Files in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new string[]
            {
                "frame1.bmp",
                "frame2.bmp",
                "frame3.bmp"
            };

            string outputPath = "output.webp";

            foreach (string path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            List<RasterImage> frames = new List<RasterImage>();
            foreach (string path in inputPaths)
            {
                RasterImage img = (RasterImage)Image.Load(path);
                frames.Add(img);
            }

            using (WebPImage webp = new WebPImage(frames[0]))
            {
                for (int i = 1; i < frames.Count; i++)
                {
                    webp.AddPage(frames[i]);
                }

                webp.Save(outputPath);
            }

            foreach (var img in frames)
            {
                img.Dispose();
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
 * 1. When you need to combine several BMP screenshots into a single animated WebP for faster web delivery.
 * 2. When you want to generate lightweight animated images for mobile apps by converting high‑resolution BMP frames to WebP using C#.
 * 3. When an e‑learning platform requires animated tutorials created from BMP diagrams without using external tools.
 * 4. When a game developer needs to package sprite animations stored as BMPs into a WebP animation to reduce asset size.
 * 5. When a server‑side service must programmatically create animated WebP thumbnails from uploaded BMP images for SEO‑friendly galleries.
 */
