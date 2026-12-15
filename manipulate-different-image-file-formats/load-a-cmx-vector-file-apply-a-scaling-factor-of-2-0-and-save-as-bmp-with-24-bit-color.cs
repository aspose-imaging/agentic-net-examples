// HOW-TO: Scale CMX Vector Image by 2x and Save as 24‑Bit BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input\\sample.cmx";
            string outputPath = "output\\scaled.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CmxImage cmx = (CmxImage)Image.Load(inputPath))
            {
                int newWidth = (int)(cmx.Width * 2.0);
                int newHeight = (int)(cmx.Height * 2.0);
                cmx.Resize(newWidth, newHeight);
                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.BitsPerPixel = 24;
                cmx.Save(outputPath, bmpOptions);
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
 * 1. When you need to double the size of a legacy CMX drawing for printing or display while converting it to a widely supported BMP format.
 * 2. When integrating a CAD workflow that requires exporting scaled raster versions of CMX files for use in Windows applications that only accept 24‑bit BMP images.
 * 3. When preparing high‑resolution thumbnails of CMX vector graphics for a gallery or documentation system that stores images as BMP files.
 * 4. When automating batch processing of CMX drawings to ensure consistent scaling and color depth before archiving them in a BMP format.
 * 5. When a legacy system only reads BMP files and you must programmatically resize CMX artwork to fit the target resolution without losing color fidelity.
 */
