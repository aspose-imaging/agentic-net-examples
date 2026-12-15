// HOW-TO: Read JPEG Exif Thumbnail and Compare Its Dimensions to Original Image in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/result.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img = Image.Load(inputPath))
            {
                // Ensure we are working with a JPEG image to access ExifData
                JpegImage jpeg = img as JpegImage;
                if (jpeg == null)
                {
                    Console.Error.WriteLine("The provided file is not a JPEG image.");
                    return;
                }

                int originalWidth = jpeg.Width;
                int originalHeight = jpeg.Height;

                var exif = jpeg.ExifData;
                Image thumbImg = exif?.Thumbnail;

                string result;

                if (thumbImg != null)
                {
                    int thumbWidth = thumbImg.Width;
                    int thumbHeight = thumbImg.Height;

                    bool sameSize = (originalWidth == thumbWidth) && (originalHeight == thumbHeight);
                    result = $"Original: {originalWidth}x{originalHeight}, Thumbnail: {thumbWidth}x{thumbHeight}, SameSize: {sameSize}";
                }
                else
                {
                    result = $"Original: {originalWidth}x{originalHeight}, Thumbnail: not present";
                }

                File.WriteAllText(outputPath, result);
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
 * 1. When you need to verify whether a JPEG's embedded Exif thumbnail matches the full‑size image dimensions for quality‑control purposes.
 * 2. When building a media library that flags images with missing or incorrectly sized Exif thumbnails.
 * 3. When generating a report that lists original JPEG dimensions alongside its thumbnail dimensions for compliance auditing.
 * 4. When optimizing storage by detecting thumbnails that are unnecessarily large and could be regenerated at a smaller size.
 * 5. When creating a diagnostic tool that logs discrepancies between an image's main dimensions and its Exif thumbnail to troubleshoot camera firmware issues.
 */
