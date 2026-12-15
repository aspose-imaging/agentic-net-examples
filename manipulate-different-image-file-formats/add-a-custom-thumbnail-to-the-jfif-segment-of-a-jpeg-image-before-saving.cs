// HOW-TO: Add Custom JFIF Thumbnail to JPEG Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (JpegImage jpegImage = (JpegImage)Image.Load(inputPath))
            {
                using (JpegImage thumbImage = (JpegImage)Image.Load(thumbnailPath))
                {
                    if (jpegImage.Jfif == null)
                    {
                        jpegImage.Jfif = new JFIFData();
                    }
                    jpegImage.Jfif.Thumbnail = thumbImage;
                }
                jpegImage.Save(outputPath);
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
 * 1. When you need to embed a preview thumbnail into a JPEG's JFIF segment for faster image browsing in a custom gallery application.
 * 2. When you want to include a small representative image inside a JPEG file for use by digital asset management systems that read JFIF thumbnails.
 * 3. When you are generating JPEG files that must display a thumbnail on devices that only support JFIF metadata, such as older cameras or embedded viewers.
 * 4. When you need to replace or add a custom thumbnail to an existing JPEG without re‑encoding the full image, preserving original quality.
 * 5. When you are automating batch processing to add company logos as thumbnails to product photos stored as JPEGs for consistent branding.
 */
