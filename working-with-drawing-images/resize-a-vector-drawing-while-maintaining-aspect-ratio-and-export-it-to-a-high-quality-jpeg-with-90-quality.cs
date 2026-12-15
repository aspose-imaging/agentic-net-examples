// HOW-TO: Resize SVG to Fixed Width and Save as High Quality JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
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
        string inputPath = "input.svg";
        string outputPath = "output/output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                int targetWidth = 800;
                double scale = (double)targetWidth / image.Width;
                int newWidth = targetWidth;
                int newHeight = (int)(image.Height * scale);

                image.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                JpegOptions jpegOptions = new JpegOptions
                {
                    Quality = 90
                };

                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate a web‑ready JPEG thumbnail from an SVG logo while preserving its proportions.
 * 2. When a marketing application must convert scalable vector artwork to a fixed‑size, 90 % quality JPEG for email newsletters.
 * 3. When an e‑commerce platform requires product illustrations in SVG to be resized to a standard width and saved as high‑quality JPEGs for faster page loads.
 * 4. When a desktop reporting tool has to embed vector diagrams as JPEG images with consistent dimensions in PDF reports.
 * 5. When a batch processing script must automate the conversion of multiple SVG icons to 800‑pixel‑wide JPEGs without distortion for use in mobile apps.
 */
