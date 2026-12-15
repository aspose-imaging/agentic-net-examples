// HOW-TO: Convert TIFF to JPEG With 95% Quality In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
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
                string inputPath = "input.tif";
                string outputPath = "output/output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                JpegOptions jpegOptions = new JpegOptions();
                jpegOptions.Quality = 95;

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, jpegOptions);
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
 * 1. When you need to reduce the file size of high‑resolution TIFF scans for web publishing while preserving most visual detail.
 * 2. When a document management system must store uploaded TIFF images as JPEGs with a specific quality setting for consistent display across browsers.
 * 3. When an automated workflow converts scanned TIFF invoices to JPEG thumbnails at 95% quality for quick preview in a C# application.
 * 4. When migrating legacy medical imaging files from TIFF to JPEG format with controlled compression using Aspose.Imaging in .NET.
 * 5. When generating JPEG versions of TIFF artwork for email newsletters, ensuring the images retain near‑original quality with a 95% setting.
 */
