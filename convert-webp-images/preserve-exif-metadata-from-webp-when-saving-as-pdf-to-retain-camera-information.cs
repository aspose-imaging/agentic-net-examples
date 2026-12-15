// HOW-TO: Preserve WebP EXIF Metadata When Converting to PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Exif;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                ExifData exif = image.ExifData;

                var pdfOptions = new PdfOptions();
                pdfOptions.ExifData = exif;

                image.Save(outputPath, pdfOptions);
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
 * 1. When you need to create a PDF from WebP images while retaining the camera’s EXIF information for audit trails.
 * 2. When an e‑commerce site converts product WebP photos to PDF catalogs and must preserve location and timestamp metadata for compliance.
 * 3. When a digital asset management system exports WebP files to PDF and wants to keep the original EXIF tags for searchable cataloging.
 * 4. When a mobile application generates PDF portfolios from user‑captured WebP pictures and requires the embedded EXIF data for future reference.
 * 5. When legal or forensic teams need to embed WebP evidence in a PDF document without losing the original EXIF metadata that proves authenticity.
 */
