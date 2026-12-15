// HOW-TO: Apply 3D LUT to PNG Region and Save as TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string cubePath = "lookup.cube";
            string outputPath = "output/output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            if (!File.Exists(cubePath))
            {
                Console.Error.WriteLine($"File not found: {cubePath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.ApplyCubeLut(cubePath, new Rectangle(0, 0, 720, 960));

                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When you need to color‑grade a specific area of a PNG image using a 3‑D lookup table and output the result as a high‑quality TIFF for printing.
 * 2. When you want to integrate Aspose.Imaging into a C# workflow to apply a .cube LUT only to a 720×960 region of an image without affecting the rest of the picture.
 * 3. When you are building an automated pipeline that converts raw PNG assets to TIFF after applying cinematic LUTs for video post‑production.
 * 4. When you must ensure the destination folder exists and handle missing input files while performing LUT‑based color correction in a .NET application.
 * 5. When you need to preserve image fidelity by saving the LUT‑processed raster as a TIFF file with default compression using Aspose.Imaging.
 */
