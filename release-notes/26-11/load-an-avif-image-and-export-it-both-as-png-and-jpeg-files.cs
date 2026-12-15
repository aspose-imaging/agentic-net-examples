// HOW-TO: Load AVIF Image and Save as PNG and JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.avif";
                string pngOutputPath = "output/output.png";
                string jpegOutputPath = "output/output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(pngOutputPath));
                Directory.CreateDirectory(Path.GetDirectoryName(jpegOutputPath));

                using (Image image = Image.Load(inputPath))
                {
                    PngOptions pngOptions = new PngOptions();
                    image.Save(pngOutputPath, pngOptions);

                    JpegOptions jpegOptions = new JpegOptions();
                    image.Save(jpegOutputPath, jpegOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a developer needs to convert user‑uploaded AVIF photos to PNG for lossless editing and to JPEG for web‑friendly thumbnails in a C# web application.
 * 2. When a desktop utility must batch‑process AVIF assets and generate both high‑quality PNG copies and smaller JPEG versions for archival and distribution.
 * 3. When an e‑commerce platform requires converting product images from AVIF to PNG for transparent backgrounds and to JPEG for faster page loads using Aspose.Imaging in .NET.
 * 4. When a mobile backend service stores images in AVIF to save space but must provide PNG and JPEG formats to legacy clients that do not support AVIF.
 * 5. When a reporting tool needs to embed AVIF charts into PDF documents, first converting them to PNG for lossless rendering and to JPEG for size‑constrained email attachments.
 */
