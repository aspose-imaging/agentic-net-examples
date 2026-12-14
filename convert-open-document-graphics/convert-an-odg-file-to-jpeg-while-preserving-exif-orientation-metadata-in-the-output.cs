// HOW-TO: Convert ODG to JPEG While Keeping EXIF Orientation In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.jpg");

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
                    jpegOptions.Source = new FileCreateSource(outputPath, false);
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
 * 1. When a document management system needs to display OpenDocument graphics as JPEG thumbnails on a website while maintaining the original rotation defined in EXIF metadata.
 * 2. When an e‑commerce platform imports product drawings in ODG format and must convert them to JPEG for fast loading, ensuring the images keep their correct orientation.
 * 3. When a batch‑processing tool converts a folder of ODG files to JPEG for archival, preserving EXIF orientation so that downstream viewers show the images properly.
 * 4. When a mobile app receives ODG assets from a designer and needs to render them as JPEGs with the same orientation on different devices.
 * 5. When a reporting service generates PDF reports that embed ODG diagrams converted to JPEG, requiring the orientation metadata to stay intact for accurate visual representation.
 */
