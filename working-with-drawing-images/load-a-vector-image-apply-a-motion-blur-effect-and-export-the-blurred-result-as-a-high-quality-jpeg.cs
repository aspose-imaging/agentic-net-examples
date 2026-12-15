// HOW-TO: Convert SVG to High Quality JPEG via PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string tempPngPath = "temp/temp.png";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(tempPngPath, false)
                };
                vectorImage.Save(tempPngPath, pngOptions);
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
            {
                var jpegOptions = new JpegOptions
                {
                    Quality = 100,
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, jpegOptions);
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
 * 1. When a web application needs to display scalable vector graphics as high‑resolution JPEG thumbnails for browsers that only support raster images.
 * 2. When an e‑commerce platform must generate product photos from SVG logos and preserve maximum quality in JPEG for printing catalogs.
 * 3. When a reporting tool converts vector diagrams into JPEG charts to embed them in PDF reports that require raster images.
 * 4. When a mobile app preprocesses SVG icons into JPEG assets to reduce rendering overhead on devices lacking SVG support.
 * 5. When a batch processing script automates the conversion of a library of SVG illustrations into high‑quality JPEGs for archival or backup purposes.
 */
