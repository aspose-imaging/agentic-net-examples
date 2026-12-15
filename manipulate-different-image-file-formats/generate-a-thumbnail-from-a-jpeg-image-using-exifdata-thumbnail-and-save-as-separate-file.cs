// HOW-TO: Extract JPEG EXIF Thumbnail and Save as Separate Image in C# (Aspose.Imaging for .NET)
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
            string outputPath = "Output/thumbnail.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                var exif = image.ExifData;
                if (exif == null)
                {
                    Console.Error.WriteLine("No EXIF data found.");
                    return;
                }

                var thumb = exif.Thumbnail;
                if (thumb == null)
                {
                    Console.Error.WriteLine("No thumbnail found in EXIF data.");
                    return;
                }

                thumb.Save(outputPath, new JpegOptions());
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
 * 1. When you need to quickly display a low‑resolution preview of a high‑resolution JPEG without loading the full image, you can extract the embedded EXIF thumbnail and save it as a separate file.
 * 2. When building a photo‑gallery web app that lists images with small previews, extracting the EXIF thumbnail reduces server load and speeds up thumbnail generation.
 * 3. When migrating legacy photo archives that already contain embedded thumbnails, you can use this code to batch‑export those thumbnails for use in mobile or thumbnail‑heavy applications.
 * 4. When creating a digital asset management system that indexes images, extracting the EXIF thumbnail allows you to generate preview icons without decoding the entire JPEG.
 * 5. When implementing a file‑upload validation routine that checks for the presence of an EXIF thumbnail, this snippet lets you verify and store the thumbnail for later processing.
 */
