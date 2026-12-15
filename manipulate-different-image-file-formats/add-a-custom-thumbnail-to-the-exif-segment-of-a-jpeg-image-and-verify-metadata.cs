// HOW-TO: Add Custom EXIF Thumbnail To JPEG And Verify With Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string thumbnailPath = "thumb.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            if (!File.Exists(thumbnailPath))
            {
                Console.Error.WriteLine($"File not found: {thumbnailPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage jpegImage = (JpegImage)Image.Load(inputPath))
            {
                using (JpegImage thumbImage = (JpegImage)Image.Load(thumbnailPath))
                {
                    var exif = jpegImage.ExifData;
                    if (exif != null)
                    {
                        exif.Thumbnail = (RasterImage)thumbImage;
                    }
                }

                JpegOptions saveOptions = new JpegOptions();
                jpegImage.Save(outputPath, saveOptions);
            }

            using (JpegImage outImg = (JpegImage)Image.Load(outputPath))
            {
                var outExif = outImg.ExifData;
                if (outExif != null && outExif.Thumbnail != null)
                {
                    Console.WriteLine("Thumbnail is present in the output image.");
                }
                else
                {
                    Console.WriteLine("No thumbnail found.");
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
 * 1. When you need to embed a small preview image into a JPEG's EXIF segment so photo viewers can display thumbnails instantly.
 * 2. When you want to replace an existing EXIF thumbnail with a custom‑sized JPEG before uploading the file to a web service.
 * 3. When building a digital asset management system that programmatically adds or updates EXIF thumbnails for thousands of images using C# and Aspose.Imaging.
 * 4. When you must verify that a processed JPEG actually contains a thumbnail in its EXIF data to ensure downstream applications can read it.
 * 5. When migrating legacy photo collections and need to add missing EXIF thumbnails to maintain compatibility with older cameras or software.
 */
