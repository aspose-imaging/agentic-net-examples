// HOW-TO: Extract JPEG EXIF Thumbnail and Compare Size with Original in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Exif;

namespace ExifThumbnailComparer
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.jpg";
            string outputPath = "thumbnail.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            try
            {
                using (Image image = Image.Load(inputPath))
                {
                    JpegImage jpegImage = image as JpegImage;
                    if (jpegImage == null)
                    {
                        Console.Error.WriteLine("The provided file is not a JPEG image.");
                        return;
                    }

                    int originalWidth = jpegImage.Width;
                    int originalHeight = jpegImage.Height;

                    ExifData exif = jpegImage.ExifData;
                    if (exif == null || exif.Thumbnail == null)
                    {
                        Console.WriteLine("No EXIF thumbnail found in the image.");
                        return;
                    }

                    using (Image thumbImage = exif.Thumbnail)
                    {
                        int thumbWidth = thumbImage.Width;
                        int thumbHeight = thumbImage.Height;

                        Console.WriteLine($"Original dimensions: {originalWidth}x{originalHeight}");
                        Console.WriteLine($"Thumbnail dimensions: {thumbWidth}x{thumbHeight}");

                        if (thumbWidth < originalWidth && thumbHeight < originalHeight)
                        {
                            Console.WriteLine("Thumbnail is smaller than the original image.");
                        }
                        else
                        {
                            Console.WriteLine("Thumbnail is not smaller than the original image.");
                        }

                        thumbImage.Save(outputPath);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to verify that the embedded EXIF thumbnail is smaller than the full‑size JPEG before generating preview images.
 * 2. When building a photo‑management tool that must detect missing or oversized thumbnails in user‑uploaded JPEGs.
 * 3. When creating a batch‑processing script to log original and thumbnail dimensions for quality‑control of digital assets.
 * 4. When developing a web service that extracts EXIF thumbnails to display quick image previews while ensuring they are not larger than the source image.
 * 5. When troubleshooting camera metadata issues by comparing the stored thumbnail size to the actual image dimensions in C#.
 */
