// HOW-TO: Read JPEG Exif Camera Model Tag in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                var exif = image.ExifData;
                string model = exif?.Model;
                Console.WriteLine($"Camera Model: {model ?? "N/A"}");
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
 * 1. When you need to display the camera model of uploaded JPEG photos in a .NET web application.
 * 2. When building a photo catalog that groups images by the device that captured them using C#.
 * 3. When validating image metadata before processing to ensure the source camera matches required specifications.
 * 4. When generating reports that list camera information for forensic analysis of JPEG files.
 * 5. When creating a batch script that logs camera models from a folder of images for inventory tracking.
 */
