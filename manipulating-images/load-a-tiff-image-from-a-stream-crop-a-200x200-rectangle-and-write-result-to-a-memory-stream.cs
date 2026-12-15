// HOW-TO: Crop a 200x200 Area From a TIFF Image in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output\\cropped.tif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (RasterImage raster = (RasterImage)image)
                {
                    Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(0, 0, 200, 200);
                    raster.Crop(cropRect);

                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    raster.Save(outputPath, tiffOptions);
                    Console.WriteLine($"Cropped image saved to {outputPath}");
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
 * 1. When you need to extract a 200 × 200 pixel region from a large TIFF scan to generate a thumbnail preview.
 * 2. When processing multi‑page TIFF documents and you want to isolate the top‑left corner of each page for further analysis.
 * 3. When a web API requires a cropped TIFF payload of exactly 200 × 200 pixels before uploading.
 * 4. When reducing the size of a high‑resolution TIFF before sending it to a legacy system that only accepts small images.
 * 5. When creating fixed‑size image tiles from a scanned map to store in a database for fast retrieval.
 */
