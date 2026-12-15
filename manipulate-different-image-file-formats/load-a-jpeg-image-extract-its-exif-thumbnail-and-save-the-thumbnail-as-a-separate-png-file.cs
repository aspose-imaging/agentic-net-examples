// HOW-TO: Extract EXIF Thumbnail from JPEG and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Exif;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "thumbnail.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (JpegImage jpeg = (JpegImage)Image.Load(inputPath))
            {
                ExifData exif = jpeg.ExifData;
                if (exif == null || exif.Thumbnail == null)
                {
                    Console.Error.WriteLine("No EXIF thumbnail found.");
                    return;
                }

                using (var thumb = exif.Thumbnail)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
                    thumb.Save(outputPath, new PngOptions());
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
 * 1. When a web application needs to display a small preview of user‑uploaded photos without loading the full‑size JPEG, developers can extract the embedded EXIF thumbnail and serve it as a lightweight PNG.
 * 2. When building a digital asset management system that indexes image metadata, extracting the EXIF thumbnail allows quick generation of catalog thumbnails for faster browsing.
 * 3. When creating a photo‑sharing mobile app that must conserve bandwidth, developers can pull the EXIF thumbnail from high‑resolution JPEGs and convert it to PNG for efficient transmission.
 * 4. When migrating legacy image archives to a new platform, extracting and saving EXIF thumbnails as separate PNG files preserves original preview images for legacy compatibility.
 * 5. When implementing automated image quality checks, extracting the EXIF thumbnail lets developers compare the embedded preview against the full image to detect mismatched orientations or corrupt data.
 */
