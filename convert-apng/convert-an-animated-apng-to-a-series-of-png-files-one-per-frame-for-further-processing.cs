// HOW-TO: Extract Frames from Animated APNG to Separate PNG Files in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Apng;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\animation.apng";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (Image image = Image.Load(inputPath))
            {
                ApngImage apng = (ApngImage)image;
                for (int i = 0; i < apng.PageCount; i++)
                {
                    RasterImage frame = (RasterImage)apng.Pages[i];
                    string outputPath = Path.Combine(outputDirectory, $"frame_{i}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    using (PngOptions pngOptions = new PngOptions())
                    {
                        frame.Save(outputPath, pngOptions);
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
 * 1. When you need to process each frame of an animated APNG individually, such as applying filters, watermarks, or OCR in a C# application.
 * 2. When you want to generate separate PNG thumbnails for every frame of an APNG to display a preview gallery on a website.
 * 3. When you must convert an APNG animation into a sequence of PNG images to feed into a video encoder or GIF creator that only accepts static frames.
 * 4. When you need to extract frames for pixel‑by‑pixel comparison in automated visual regression tests within a .NET CI/CD pipeline.
 * 5. When you are building a game asset pipeline that requires static PNG sprites extracted from an APNG animation for use in sprite sheets.
 */
