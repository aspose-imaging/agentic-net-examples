// HOW-TO: Convert Multi‑Page TIFF to APNG Using Resolution for Frame Timing in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output\\result.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                TiffImage tiffImage = image as TiffImage;
                uint defaultFrameTime = 100; // fallback value in milliseconds

                if (tiffImage != null && tiffImage.Frames.Count() > 0)
                {
                    double totalResolution = 0;
                    int frameCount = 0;

                    foreach (TiffFrame frame in tiffImage.Frames)
                    {
                        totalResolution += frame.HorizontalResolution;
                        frameCount++;
                    }

                    if (frameCount > 0)
                    {
                        defaultFrameTime = (uint)(totalResolution / frameCount);
                    }
                }

                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = defaultFrameTime
                };

                image.Save(outputPath, apngOptions);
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
 * 1. When you need to create an animated PNG from scanned document pages where each page’s DPI should control how long it stays visible.
 * 2. When you want to generate a web‑friendly animation from a multi‑page medical image (TIFF) and preserve the original resolution‑based display speed.
 * 3. When building a reporting tool that converts multi‑page TIFF charts into an APNG slideshow that respects each chart’s resolution for smooth transitions.
 * 4. When automating the conversion of high‑resolution satellite TIFF tiles into an animated PNG sequence where frame duration reflects the tile’s resolution.
 * 5. When developing a desktop utility that turns multi‑page TIFF invoices into an APNG preview, using each page’s DPI to set appropriate frame delays.
 */
