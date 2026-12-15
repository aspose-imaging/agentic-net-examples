// HOW-TO: How to Deskew a PSD and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.psd";
            string outputPath = "Output\\deskewed.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.NormalizeAngle(false, Color.White);

                using (PngOptions pngOptions = new PngOptions())
                {
                    pngOptions.Source = new FileCreateSource(outputPath, false);
                    image.Save(outputPath, pngOptions);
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
 * 1. When you receive scanned Photoshop PSD files that are slightly rotated and need a correctly oriented PNG for web display.
 * 2. When an automated workflow must correct the tilt of layered PSD artwork before converting it to a lightweight PNG for thumbnails.
 * 3. When a batch job processes design assets, deskewing each PSD to ensure accurate measurements and then exporting them as PNG for downstream reporting.
 * 4. When a .NET application integrates Aspose.Imaging to straighten misaligned PSD scans and store the result in a lossless PNG format for archival.
 * 5. When you need to programmatically remove angular distortion from a PSD and generate a PNG that can be opened by any image viewer without requiring Photoshop.
 */
