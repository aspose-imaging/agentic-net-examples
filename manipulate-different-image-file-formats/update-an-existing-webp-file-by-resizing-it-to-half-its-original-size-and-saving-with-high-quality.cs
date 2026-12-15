// HOW-TO: Resize WebP Image to Half Size with High Quality in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output/output.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = (WebPImage)Image.Load(inputPath))
            {
                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                var options = new WebPOptions
                {
                    Quality = 100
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

/*
 * Real-World Use Cases:
 * 1. When you need to generate smaller thumbnail versions of WebP photos for faster web page loading while preserving maximum visual quality.
 * 2. When an e‑commerce platform must downscale product images stored as WebP to meet mobile device bandwidth constraints.
 * 3. When a content management system automatically creates reduced‑size WebP assets for email newsletters without losing detail.
 * 4. When a photo‑editing application offers a “Save for Web” feature that resizes WebP files to half their dimensions at the highest quality setting.
 * 5. When a batch‑processing script updates existing WebP assets to a consistent size for a machine‑learning dataset.
 */
