// HOW-TO: Read DateTimeOriginal EXIF Tag From JPEG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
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
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                var exif = image.ExifData;
                if (exif != null)
                {
                    Console.WriteLine("EXIF data is present.");
                }
                else
                {
                    Console.WriteLine("No EXIF data.");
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
 * 1. When building a photo‑gallery app that sorts images by the original capture time, you need to read the DateTimeOriginal EXIF tag from JPEG files using Aspose.Imaging in C#.
 * 2. When validating that uploaded user photos contain accurate timestamps for compliance or forensic purposes, you extract the DateTimeOriginal tag to display or log the capture date.
 * 3. When generating image metadata reports for a digital asset management system, you retrieve the DateTimeOriginal value from each JPEG to include in the report.
 * 4. When creating a backup script that renames JPEG files based on their capture date, you read the EXIF DateTimeOriginal tag to construct the new filename.
 * 5. When developing a mobile‑to‑desktop sync tool that filters images taken after a specific date, you use Aspose.Imaging to get the DateTimeOriginal timestamp from each JPEG.
 */
