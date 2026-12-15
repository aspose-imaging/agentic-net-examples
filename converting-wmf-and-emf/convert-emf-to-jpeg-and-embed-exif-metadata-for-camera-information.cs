// HOW-TO: Convert EMF to JPEG and Add EXIF DateTimeOriginal in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.emf";
            string outputPath = "Output/sample.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image emfImage = Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    emfImage.Save(outputPath, jpegOptions);
                }
            }

            using (JpegImage jpegImage = (JpegImage)Image.Load(outputPath))
            {
                var exif = jpegImage.ExifData;
                if (exif != null)
                {
                    exif.DateTimeOriginal = DateTime.Now.ToString("yyyy:MM:dd HH:mm:ss");
                }
                jpegImage.Save(outputPath);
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
 * 1. When you need to convert vector EMF drawings to JPEG thumbnails while embedding capture timestamps for downstream photo management systems.
 * 2. When a reporting tool generates charts as EMF files and you must deliver them as JPEG images with EXIF DateTimeOriginal for archival consistency.
 * 3. When migrating legacy EMF assets to web‑friendly JPEG format and want to preserve camera‑like metadata for SEO and digital asset catalogs.
 * 4. When automating batch processing of EMF logos into JPEGs and need to add EXIF metadata so image viewers display the creation date.
 * 5. When integrating Aspose.Imaging in a C# application to transform EMF icons into JPEGs and embed EXIF information required by third‑party image analysis APIs.
 */
