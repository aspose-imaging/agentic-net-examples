// HOW-TO: Export High Resolution JPEG to HTML5 Canvas with Downscaling in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output\\photo.html";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.RasterImage image = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int maxWidth = 1920;
                int maxHeight = 1080;
                double widthRatio = (double)maxWidth / image.Width;
                double heightRatio = (double)maxHeight / image.Height;
                double ratio = Math.Min(widthRatio, heightRatio);

                if (ratio < 1.0)
                {
                    int newWidth = (int)(image.Width * ratio);
                    int newHeight = (int)(image.Height * ratio);
                    image.Resize(newWidth, newHeight, Aspose.Imaging.ResizeType.NearestNeighbourResample);
                }

                var options = new Html5CanvasOptions();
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
 * 1. When you need to display a large photograph on a web page without slowing the browser, you can resize the JPEG to fit a 1920x1080 viewport and export it as an HTML5 Canvas file using C#.
 * 2. When building a photo‑gallery application that generates lightweight HTML5 Canvas previews from high‑resolution images on the server side, this code automates the downscaling and conversion process.
 * 3. When optimizing images for responsive design, you can programmatically shrink oversized JPEGs to the target screen size and embed them directly into Canvas elements for fast client‑side rendering.
 * 4. When creating automated reports that embed high‑quality pictures as interactive Canvas graphics, the snippet ensures the images are scaled to typical monitor dimensions before saving as .html.
 * 5. When migrating legacy desktop image assets to a modern web format, this C# routine converts each JPEG to an HTML5 Canvas representation while preserving aspect ratio and limiting dimensions to 1920x1080.
 */
