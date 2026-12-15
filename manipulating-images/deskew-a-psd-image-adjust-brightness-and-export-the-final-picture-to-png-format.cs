// HOW-TO: Deskew PSD Image, Adjust Brightness, and Save as PNG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input\\input.psd";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.NormalizeAngle(false, Color.LightGray);
                raster.AdjustBrightness(50);

                PngOptions pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to correct a scanned Photoshop file that is slightly rotated, enhance its lighting, and deliver a web‑ready PNG using C#.
 * 2. When an automated workflow must convert legacy PSD assets to PNG while automatically straightening and brightening them for e‑commerce product listings.
 * 3. When a desktop application processes user‑uploaded PSD designs, removes skew, improves visibility, and stores the result as a PNG for further editing.
 * 4. When a batch job prepares marketing graphics by normalizing angles, adjusting brightness, and exporting them to PNG format for faster loading on websites.
 * 5. When you integrate Aspose.Imaging in a C# service to clean up misaligned PSD images, boost their contrast, and provide PNG thumbnails for preview panels.
 */
