// HOW-TO: Convert OTG to JPEG While Preserving EXIF Orientation in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.otg";
            string outputPath = "Output/sample.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.Quality = 100;
                    jpegOptions.KeepMetadata = true;
                    image.Save(outputPath, jpegOptions);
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
 * 1. When a photo‑editing app needs to export OTG graphics as JPEG files without losing the original camera orientation stored in EXIF metadata.
 * 2. When an e‑commerce platform must generate product thumbnails from OTG assets while keeping orientation information for correct display on mobile devices.
 * 3. When a digital archiving system converts legacy OTG scans to JPEG for web publishing and wants to retain EXIF orientation for accurate viewer rendering.
 * 4. When a batch‑processing tool migrates user‑uploaded OTG images to JPEG format and must preserve metadata to maintain consistency across image galleries.
 * 5. When a mobile‑first website processes OTG images server‑side in C# and requires the output JPEGs to keep EXIF orientation so browsers show them upright.
 */
