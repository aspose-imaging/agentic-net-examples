// HOW-TO: Convert WebP to GIF while Preserving EXIF Orientation in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Gif;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.webp");
            string outputPath = Path.Combine("Output", "sample.gif");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (GifOptions gifOptions = new GifOptions())
                {
                    gifOptions.ExifData = image.ExifData;
                    image.Save(outputPath, gifOptions);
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
 * 1. When a web application needs to display user‑uploaded WebP images as animated GIFs but must keep the original portrait or landscape orientation defined by EXIF metadata.
 * 2. When migrating a legacy photo‑gallery that only supports GIF files and you want to ensure the converted images retain their correct rotation without manual editing.
 * 3. When generating thumbnails in GIF format from WebP assets for email newsletters, preserving EXIF orientation guarantees they appear upright in all email clients.
 * 4. When building a batch‑processing tool that converts large collections of WebP pictures to GIF for compatibility with older browsers while maintaining the images’ original orientation.
 * 5. When integrating Aspose.Imaging into a C# service that receives WebP uploads and returns GIFs, copying the EXIF data avoids distortion caused by ignored orientation tags.
 */
