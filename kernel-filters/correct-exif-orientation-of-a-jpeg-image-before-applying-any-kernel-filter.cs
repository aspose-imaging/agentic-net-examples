// HOW-TO: Correct JPEG EXIF Orientation Before Applying Filters in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (JpegImage jpeg = (JpegImage)Image.Load(inputPath))
            {
                if (!jpeg.IsCached)
                    jpeg.CacheData();

                var exif = jpeg.ExifData;
                if (exif != null)
                {
                    int orientation = (int)exif.Orientation;
                    switch (orientation)
                    {
                        case 2:
                            jpeg.RotateFlip(RotateFlipType.RotateNoneFlipX);
                            break;
                        case 3:
                            jpeg.RotateFlip(RotateFlipType.Rotate180FlipNone);
                            break;
                        case 4:
                            jpeg.RotateFlip(RotateFlipType.RotateNoneFlipY);
                            break;
                        case 5:
                            jpeg.RotateFlip(RotateFlipType.Rotate90FlipX);
                            break;
                        case 6:
                            jpeg.RotateFlip(RotateFlipType.Rotate90FlipNone);
                            break;
                        case 7:
                            jpeg.RotateFlip(RotateFlipType.Rotate270FlipX);
                            break;
                        case 8:
                            jpeg.RotateFlip(RotateFlipType.Rotate270FlipNone);
                            break;
                        default:
                            break;
                    }
                }

                JpegOptions options = new JpegOptions();
                jpeg.Save(outputPath, options);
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
 * 1. When uploading photos taken on smartphones, you need to normalize EXIF orientation so the image displays correctly in a web gallery.
 * 2. When processing scanned documents, you must rotate and flip JPEGs based on EXIF data before performing OCR or other analysis.
 * 3. When preparing images for a machine‑learning pipeline, correcting orientation ensures consistent input for convolutional kernels.
 * 4. When generating thumbnails for a mobile app, fixing the JPEG orientation prevents upside‑down or mirrored previews.
 * 5. When batch‑converting user‑submitted pictures for an e‑commerce site, you need to apply the proper rotation so product photos appear upright.
 */
