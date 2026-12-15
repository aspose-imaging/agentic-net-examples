// HOW-TO: Add Same Thumbnail to JFIF and EXIF Segments of JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                if (image.Jfif == null)
                {
                    image.Jfif = new JFIFData();
                }

                int thumbWidth = image.Width / 4;
                int thumbHeight = image.Height / 4;

                JpegImage thumbnail = null;
                using (MemoryStream ms = new MemoryStream())
                {
                    image.Save(ms, new JpegOptions());
                    ms.Position = 0;
                    thumbnail = (JpegImage)Image.Load(ms);
                }

                thumbnail.Resize(thumbWidth, thumbHeight);
                image.Jfif.Thumbnail = thumbnail;
                if (image.ExifData != null)
                {
                    image.ExifData.Thumbnail = thumbnail;
                }

                string outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir ?? ".");
                image.Save(outputPath);
                thumbnail.Dispose();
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
 * 1. When you need to embed a preview image that appears in both JFIF and EXIF metadata so any viewer can display the thumbnail.
 * 2. When generating JPEG files for digital cameras or photo‑management software that expects a thumbnail in both JFIF and EXIF sections.
 * 3. When creating web‑optimized JPEGs that must show a small preview in browsers and image editors that read either metadata block.
 * 4. When updating existing JPEGs to include a consistent thumbnail after resizing the original image for faster cataloging.
 * 5. When building a C# batch‑processing tool that adds or replaces thumbnails in large collections of JPEGs for searchable image databases.
 */
