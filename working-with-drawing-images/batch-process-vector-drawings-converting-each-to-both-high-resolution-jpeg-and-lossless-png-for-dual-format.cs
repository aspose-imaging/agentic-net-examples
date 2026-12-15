// HOW-TO: Batch Convert Vector Drawings To High-Resolution JPEG And PNG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory);

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string jpegOutputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".jpg");
                string pngOutputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(jpegOutputPath));
                Directory.CreateDirectory(Path.GetDirectoryName(pngOutputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions { Quality = 100 };
                    image.Save(jpegOutputPath, jpegOptions);

                    var pngOptions = new PngOptions();
                    image.Save(pngOutputPath, pngOptions);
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
 * 1. When you need to generate web‑ready JPEG previews and archival PNG copies of a large set of SVG or AI files for an online portfolio.
 * 2. When an e‑commerce platform must provide both fast‑loading product thumbnails (JPEG) and lossless graphics for print (PNG) from a batch of vector assets.
 * 3. When a marketing team requires automated conversion of designer‑exported vector illustrations into two distribution formats for email campaigns and high‑quality PDFs.
 * 4. When a document management system has to store a compressed JPEG version for quick preview and a PNG version for legal‑grade preservation of each uploaded vector file.
 * 5. When a desktop application processes dozens of vector drawings overnight, creating high‑resolution JPEGs for UI display and PNGs for further image manipulation.
 */
