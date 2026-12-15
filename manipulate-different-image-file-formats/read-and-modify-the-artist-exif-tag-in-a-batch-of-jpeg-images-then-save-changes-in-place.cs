// HOW-TO: Batch Update Artist EXIF Tag in JPEG Files Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add JPEG files and rerun.");
                return;
            }

            string[] jpgFiles = Directory.GetFiles(inputDirectory, "*.jpg");
            string[] jpegFiles = Directory.GetFiles(inputDirectory, "*.jpeg");
            var allFiles = jpgFiles.Concat(jpegFiles).ToArray();

            foreach (var filePath in allFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue;
                }

                using (JpegImage image = (JpegImage)Image.Load(filePath))
                {
                    if (image.ExifData != null)
                    {
                        image.ExifData.Artist = "New Artist";
                    }

                    string dir = Path.GetDirectoryName(filePath);
                    Directory.CreateDirectory(dir);
                    image.Save(filePath);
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
 * 1. When you need to correct or replace the photographer’s name across a large collection of JPEG photos before publishing them online.
 * 2. When a digital asset management system requires consistent Artist metadata for all JPEG images imported in bulk.
 * 3. When you are preparing a photo archive for copyright compliance and must embed the correct author information in each file’s EXIF data.
 * 4. When a photo‑sharing application must rewrite the Artist tag of user‑uploaded JPEGs without creating new files.
 * 5. When automating a workflow that standardizes EXIF metadata for marketing assets stored in a shared folder.
 */
