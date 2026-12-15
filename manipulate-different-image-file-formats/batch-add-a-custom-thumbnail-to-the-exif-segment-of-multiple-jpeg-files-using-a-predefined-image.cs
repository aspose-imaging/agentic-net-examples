// HOW-TO: Add Custom Thumbnail to Multiple JPEG EXIF Segments in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";
            string thumbnailPath = "thumbnail.jpg";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            if (!File.Exists(thumbnailPath))
            {
                Console.Error.WriteLine($"File not found: {thumbnailPath}");
                return;
            }

            byte[] thumbnailBytes = File.ReadAllBytes(thumbnailPath);

            string[] files = Directory.GetFiles(inputDirectory, "*.jpg");
            string[] jpegFiles = Directory.GetFiles(inputDirectory, "*.jpeg");
            string[] allFiles = new string[files.Length + jpegFiles.Length];
            files.CopyTo(allFiles, 0);
            jpegFiles.CopyTo(allFiles, files.Length);

            foreach (string inputPath in allFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (JpegImage jpeg = (JpegImage)Image.Load(inputPath))
                {
                    if (jpeg.ExifData == null)
                    {
                        jpeg.ExifData = new Aspose.Imaging.Exif.JpegExifData();
                    }

                    using (RasterImage thumb = (RasterImage)Image.Load(new MemoryStream(thumbnailBytes)))
                    {
                        jpeg.ExifData.Thumbnail = thumb;
                    }

                    jpeg.Save(outputPath);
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
 * 1. When you need to embed a company logo as a thumbnail into the EXIF data of a large collection of JPEG photos for consistent branding in galleries.
 * 2. When you want to generate preview thumbnails for thousands of JPEG images automatically before uploading them to a digital asset management system.
 * 3. When a photo‑sharing application requires each uploaded JPEG to contain a custom thumbnail so that mobile devices can display a fast preview without decoding the full image.
 * 4. When you are preparing a batch of product images for an e‑commerce site and must add a standardized thumbnail to the EXIF segment for SEO‑friendly image listings.
 * 5. When you need to update the EXIF metadata of existing JPEG files with a specific thumbnail image as part of a migration or archival process using C# and Aspose.Imaging.
 */
