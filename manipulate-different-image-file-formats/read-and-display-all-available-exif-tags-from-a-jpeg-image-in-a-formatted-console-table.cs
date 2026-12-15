// HOW-TO: How to Detect EXIF Data in a JPEG Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.jpg");
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (JpegImage image = (JpegImage)Aspose.Imaging.Image.Load(inputPath))
            {
                var exifData = image.ExifData;
                if (exifData == null)
                {
                    Console.WriteLine("No EXIF data found.");
                    return;
                }

                Console.WriteLine("EXIF data is present.");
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
 * 1. When building a C# console tool that validates whether uploaded JPEG photos contain any EXIF metadata before processing them further.
 * 2. When creating a batch image import routine that needs to skip files lacking EXIF information to avoid errors in downstream analytics.
 * 3. When developing a diagnostic script to quickly check if a JPEG captured by a camera includes orientation or GPS tags using Aspose.Imaging.
 * 4. When implementing a file‑verification step in an automated pipeline that confirms JPEG images have embedded EXIF data for compliance reporting.
 * 5. When writing a simple C# utility to inform users whether their JPEG images contain EXIF data, helping them decide if they need to run additional metadata extraction.
 */
