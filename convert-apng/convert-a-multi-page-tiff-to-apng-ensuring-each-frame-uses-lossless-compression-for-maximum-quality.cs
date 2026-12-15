// HOW-TO: Convert Multi‑Page TIFF to Lossless APNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/multipage.tif";
            string outputPath = "output/converted.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
            {
                if (tiffImage.PageCount == 0)
                {
                    Console.Error.WriteLine("The TIFF file contains no pages.");
                    return;
                }

                tiffImage.ActiveFrame = tiffImage.Frames[0];
                int width = tiffImage.ActiveFrame.Width;
                int height = tiffImage.ActiveFrame.Height;

                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (ApngImage apngImage = (ApngImage)Image.Create(apngOptions, width, height))
                {
                    foreach (var frame in tiffImage.Frames)
                    {
                        tiffImage.ActiveFrame = frame;
                        apngImage.AddFrame(tiffImage.ActiveFrame);
                    }

                    apngImage.Save();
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
 * 1. When you need to turn a multi‑page scanned document stored as a TIFF into an animated PNG for web display while keeping every frame losslessly compressed.
 * 2. When you want to generate high‑quality animated product previews from multi‑page TIFF assets without introducing compression artifacts.
 * 3. When a medical imaging application must convert multi‑frame TIFF scans into a lossless APNG for easy sharing with clinicians.
 * 4. When you are building a batch‑processing tool that converts large collections of TIFF files into animated PNGs for inclusion in email newsletters.
 * 5. When you need to create an animated PNG slideshow from a series of TIFF pages for a digital signage system that requires true‑color with alpha support.
 */
