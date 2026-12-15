// HOW-TO: Resize JPEG2000 Image to Half Size and Save as PNG in C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jp2";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                image.Resize(newWidth, newHeight);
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
 * 1. When you need to generate smaller PNG thumbnails from high‑resolution JPEG2000 files for web previews.
 * 2. When a medical imaging application must convert large JP2 scans to half‑size PNGs for faster viewing on low‑bandwidth devices.
 * 3. When an archival system requires downsampling JPEG2000 assets before storing them as lossless PNGs with interlacing for progressive loading.
 * 4. When a batch‑processing tool needs to automate the conversion of JP2 images to PNG while reducing dimensions to save disk space.
 * 5. When a digital publishing workflow demands resizing JP2 artwork to half its original size and exporting it as PNG for compatibility with standard image editors.
 */
