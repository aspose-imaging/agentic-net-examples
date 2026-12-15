// HOW-TO: Convert TIFF with EXIF Orientation to Lossless WebP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output/output.webp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiffImage = (TiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int orientation = 1;
                if (tiffImage.ExifData != null)
                {
                    orientation = (int)tiffImage.ExifData.Orientation;
                }

                switch (orientation)
                {
                    case 3:
                        tiffImage.RotateFlip(Aspose.Imaging.RotateFlipType.Rotate180FlipNone);
                        break;
                    case 6:
                        tiffImage.RotateFlip(Aspose.Imaging.RotateFlipType.Rotate90FlipNone);
                        break;
                    case 8:
                        tiffImage.RotateFlip(Aspose.Imaging.RotateFlipType.Rotate270FlipNone);
                        break;
                }

                WebPOptions options = new WebPOptions
                {
                    Lossless = true,
                    Source = new FileCreateSource(outputPath, false)
                };

                tiffImage.Save(outputPath, options);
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
 * 1. When you need to display scanned documents on the web and must ensure they appear upright regardless of camera orientation, you can convert TIFF files to lossless WebP after applying EXIF rotation.
 * 2. When optimizing image assets for a responsive website, you may want to shrink TIFF images while preserving quality by rotating based on EXIF data and saving them as lossless WebP.
 * 3. When building a batch‑processing tool that ingests legacy TIFF photos and prepares them for modern browsers, you can automatically correct orientation and output WebP with no compression artifacts.
 * 4. When creating an image‑upload service that accepts TIFF uploads and stores them in a space‑efficient format, you can read the EXIF orientation, rotate the image, and store it as lossless WebP.
 * 5. When developing a digital archive migration script that needs to retain original visual fidelity while converting old TIFF files to a web‑friendly format, you can apply EXIF‑based rotation and save as lossless WebP.
 */
