// HOW-TO: Add One Hour To JPEG DateTimeOriginal EXIF Tag In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                Aspose.Imaging.Exif.JpegExifData exif = image.ExifData;
                if (exif != null && !string.IsNullOrEmpty(exif.DateTimeOriginal))
                {
                    DateTime dt = DateTime.Parse(exif.DateTimeOriginal);
                    dt = dt.AddHours(1);
                    exif.DateTimeOriginal = dt.ToString("yyyy:MM:dd HH:mm:ss");
                }

                image.Save(outputPath);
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
 * 1. When you need to correct the capture timestamp of JPEG photos taken in a different time zone before publishing them online.
 * 2. When a batch job must compensate for a camera’s clock drift by adding one hour to the DateTimeOriginal EXIF field of each image.
 * 3. When synchronizing image metadata with server logs that use a one‑hour offset, you can programmatically update the JPEG EXIF timestamp.
 * 4. When preparing photographs for legal or compliance review and must adjust the recorded time to reflect daylight‑saving changes.
 * 5. When building a photo‑sorting application that relies on accurate EXIF dates, you can shift each JPEG’s DateTimeOriginal by one hour.
 */
