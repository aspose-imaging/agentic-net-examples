// HOW-TO: Extract Embedded TIFF Thumbnail and Save as WebP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main()
    {
        string inputPath = "input.tiff";
        string outputPath = "output\\thumbnail.webp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image image = Image.Load(inputPath))
            {
                if (image.ExifData?.Thumbnail == null)
                {
                    Console.Error.WriteLine("No embedded thumbnail found.");
                    return;
                }

                using (Image thumbnail = image.ExifData.Thumbnail)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    var webpOptions = new WebPOptions();
                    thumbnail.Save(outputPath, webpOptions);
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
 * 1. When you need to generate lightweight preview images from high‑resolution TIFF files for web galleries.
 * 2. When processing scanned documents that contain EXIF thumbnails and you want to convert those thumbnails to WebP for faster loading.
 * 3. When building a document management system that extracts embedded thumbnails from TIFFs to display in a UI without loading the full image.
 * 4. When optimizing storage by converting small embedded TIFF thumbnails to the more efficient WebP format for archival.
 * 5. When creating thumbnails for mobile apps that require WebP support from source TIFF images with embedded previews.
 */
