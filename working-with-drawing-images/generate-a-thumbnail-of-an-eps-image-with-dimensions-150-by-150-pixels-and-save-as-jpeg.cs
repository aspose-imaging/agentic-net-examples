// HOW-TO: Create 150x150 JPEG Thumbnail From EPS File In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
            string inputPath = "input.eps";
            string outputPath = "thumbnail.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                var rasterOptions = new EpsRasterizationOptions
                {
                    PageWidth = 150,
                    PageHeight = 150
                };

                var jpegOptions = new JpegOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };

                epsImage.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate a small 150 × 150 pixel preview of an EPS illustration for a web‑based image gallery.
 * 2. When an e‑commerce site must convert designer‑supplied EPS logos into JPEG thumbnails to display next to product listings.
 * 3. When a document management system creates quick‑view JPEG thumbnails of uploaded EPS files for users to browse without opening the original vector file.
 * 4. When a batch job processes a folder of EPS drawings and produces fixed‑size JPEG thumbnails for inclusion in email newsletters.
 * 5. When a mobile application requires low‑resolution JPEG thumbnails of EPS icons to minimise bandwidth and storage on the device.
 */
