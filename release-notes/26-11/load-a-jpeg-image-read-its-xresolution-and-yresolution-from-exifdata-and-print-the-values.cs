// HOW-TO: Read JPEG EXIF Resolution Values With Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Exif;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image image = Image.Load(inputPath))
            {
                ExifData exif = image.ExifData;
                var xResolution = exif.XResolution;
                var yResolution = exif.YResolution;

                Console.WriteLine($"XResolution: {xResolution}");
                Console.WriteLine($"YResolution: {yResolution}");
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
 * 1. When you need to verify the DPI settings of a JPEG before printing it in a .NET application.
 * 2. When you want to extract image resolution metadata to adjust layout calculations in a photo‑gallery website.
 * 3. When building a batch‑processing tool that logs the XResolution and YResolution of uploaded images for quality‑control reports.
 * 4. When developing a digital asset management system that records EXIF resolution data to support searchable metadata.
 * 5. When troubleshooting mismatched image scaling by comparing the stored EXIF resolution values with expected dimensions.
 */
