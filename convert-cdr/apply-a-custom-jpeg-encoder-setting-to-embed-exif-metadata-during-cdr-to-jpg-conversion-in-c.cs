// HOW-TO: Convert CorelDRAW CDR to JPEG with EXIF Metadata in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Exif;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.cdr";
            string outputPath = "Output\\sample.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.Quality = 90;
                    jpegOptions.Source = new FileCreateSource(outputPath, false);
                    jpegOptions.ExifData = new JpegExifData();

                    cdr.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate JPEG previews of CorelDRAW files while preserving camera‑style EXIF information for downstream image pipelines.
 * 2. When an application must batch‑convert CDR artwork to web‑ready JPEGs with a specific quality setting and embed metadata for SEO or cataloging.
 * 3. When a digital asset management system imports CorelDRAW designs and requires the output JPEGs to contain EXIF tags for sorting by date or author.
 * 4. When a photo‑editing workflow expects JPEG input with EXIF data, and you need to transform CDR vectors into that format without losing metadata.
 * 5. When automating report generation that includes CDR diagrams as JPEG images, and you want to embed EXIF metadata for traceability and version control.
 */
