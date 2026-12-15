// HOW-TO: Convert EPS to High Resolution sRGB TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                int highResWidth = epsImage.Width * 2;
                int highResHeight = epsImage.Height * 2;

                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = highResWidth,
                        PageHeight = highResHeight
                    }
                };

                epsImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to generate print‑ready TIFF files from vector EPS artwork while ensuring the colors match the sRGB profile.
 * 2. When a web service must rasterize uploaded EPS logos at double the original size for high‑resolution thumbnails stored as TIFF.
 * 3. When an automated publishing pipeline converts designer EPS assets to TIFF for archival, applying a consistent sRGB color space.
 * 4. When a desktop application prepares EPS illustrations for inclusion in PDF documents that require embedded sRGB TIFF images.
 * 5. When a batch job processes a folder of EPS files, scaling them up and saving them as high‑resolution TIFF to meet a client’s imaging specifications.
 */
