// HOW-TO: Generate PNG Thumbnail of CMX Image and Convert to JPG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.cmx");
            string thumbnailPath = Path.Combine("Output", "sample_thumbnail.png");
            string outputPath = Path.Combine("Output", "sample_converted.jpg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(thumbnailPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image cmxImage = Image.Load(inputPath))
            {
                // Create thumbnail
                using (Image thumbnail = Image.Load(inputPath))
                {
                    thumbnail.Resize(150, 150);
                    using (PngOptions pngOptions = new PngOptions())
                    {
                        thumbnail.Save(thumbnailPath, pngOptions);
                    }
                }

                // Convert original CMX to JPG
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    cmxImage.Save(outputPath, jpegOptions);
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
 * 1. When you need to show a small preview of a CMX drawing in a web gallery before letting users download the full‑size image.
 * 2. When an application must create a lightweight PNG thumbnail for faster UI rendering while still keeping the original CMX content for later conversion to JPEG.
 * 3. When you want to batch‑process legacy CMX files, generating preview thumbnails and converting them to a more widely supported JPG format for downstream systems.
 * 4. When a document management system stores CMX files but requires a PNG preview for thumbnails and a JPEG version for email attachments.
 * 5. When a reporting tool needs to display a small image of a CMX diagram alongside other data, then archive the full‑resolution JPEG for long‑term storage.
 */
