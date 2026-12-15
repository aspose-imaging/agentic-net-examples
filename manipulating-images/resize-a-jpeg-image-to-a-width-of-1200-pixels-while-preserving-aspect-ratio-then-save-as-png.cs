// HOW-TO: Resize JPEG to 1200px Width and Save as PNG in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output\\resized.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int originalWidth = image.Width;
                int originalHeight = image.Height;

                int newWidth = 1200;
                int newHeight = (int)Math.Round((double)originalHeight * newWidth / originalWidth);

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                PngOptions options = new PngOptions();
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
 * 1. When you need to generate web‑optimized PNG thumbnails from high‑resolution JPEG photos while keeping the original aspect ratio.
 * 2. When an e‑commerce platform must convert product JPEG images to a fixed 1200‑pixel width PNG for consistent display across browsers.
 * 3. When a content management system automatically resizes uploaded JPEG banners to 1200 px wide and stores them as lossless PNG files.
 * 4. When a batch‑processing tool prepares JPEG assets for print by resizing them to a specific width and saving them in PNG format for further editing.
 * 5. When a mobile app backend must downscale user‑submitted JPEG images to a standard width and convert them to PNG to reduce bandwidth and ensure uniform image handling.
 */
