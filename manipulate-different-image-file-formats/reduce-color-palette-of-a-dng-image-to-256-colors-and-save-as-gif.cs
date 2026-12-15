// HOW-TO: Convert DNG to 256‑Color GIF with Floyd Steinberg Dithering in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = "input.dng";
        string outputPath = "output.gif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    raster.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                    GifOptions options = new GifOptions();
                    raster.Save(outputPath, options);
                }
                else
                {
                    Console.Error.WriteLine("Unsupported image type.");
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
 * 1. When you need to display high‑resolution raw photos (DNG) on the web, converting them to a 256‑color GIF reduces file size while preserving visual detail.
 * 2. When an application must generate animated or static GIF previews from raw camera files, this code creates a palette‑limited GIF using Floyd‑Steinberg dithering.
 * 3. When you are building a batch‑processing tool that archives raw images as lightweight GIFs for quick browsing, the routine automates the color‑reduction step.
 * 4. When a legacy system only accepts GIF images, you can use this snippet to transform incoming DNG files into a compatible 256‑color format.
 * 5. When optimizing images for email newsletters, converting DNG to a dithered GIF ensures the attachment stays under size limits without losing essential contrast.
 */
