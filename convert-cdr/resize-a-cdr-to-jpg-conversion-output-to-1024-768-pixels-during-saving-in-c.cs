// HOW-TO: Resize CDR to JPEG 1024x768 While Saving in C# (Aspose.Imaging for .NET)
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

            using (Image image = Image.Load(inputPath))
            {
                VectorRasterizationOptions rasterOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = 1024,
                    PageHeight = 768
                };

                JpegOptions jpegOptions = new JpegOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };

                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate web‑ready thumbnail JPEGs from CorelDRAW (.cdr) files at a fixed 1024×768 resolution in a C# application.
 * 2. When an automated batch process must convert legacy CDR artwork to compressed JPEGs sized for email attachments without manual resizing.
 * 3. When a reporting tool requires embedding CorelDRAW diagrams as JPEG images that fit a predefined layout of 1024×768 pixels.
 * 4. When a cloud service needs to rasterize vector CDR files on the fly and deliver them as JPEGs optimized for display on standard monitors.
 * 5. When you want to ensure consistent image dimensions while converting CDR files to JPEGs for a content management system using Aspose.Imaging in .NET.
 */
