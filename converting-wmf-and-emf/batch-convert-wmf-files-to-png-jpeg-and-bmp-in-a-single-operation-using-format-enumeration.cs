// HOW-TO: Batch Convert WMF to PNG JPEG BMP Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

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

            string[] files = Directory.GetFiles(inputDirectory, "*.wmf");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    // PNG
                    string pngPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                    Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
                    using (PngOptions pngOptions = new PngOptions())
                    {
                        image.Save(pngPath, pngOptions);
                    }

                    // JPEG
                    string jpegPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".jpg");
                    Directory.CreateDirectory(Path.GetDirectoryName(jpegPath));
                    using (JpegOptions jpegOptions = new JpegOptions())
                    {
                        image.Save(jpegPath, jpegOptions);
                    }

                    // BMP
                    string bmpPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(bmpPath));
                    using (BmpOptions bmpOptions = new BmpOptions())
                    {
                        image.Save(bmpPath, bmpOptions);
                    }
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
 * 1. When you need to generate web‑ready PNG, JPEG, and BMP thumbnails from a collection of legacy WMF vector files in a .NET application.
 * 2. When an automated build process must convert all WMF assets in a folder to multiple raster formats for cross‑platform compatibility.
 * 3. When a reporting tool requires WMF diagrams to be saved as PNG for transparent backgrounds, JPEG for compressed previews, and BMP for high‑color fidelity.
 * 4. When migrating a design library from Windows Metafile to standard image formats to support mobile devices that cannot render WMF.
 * 5. When a batch image‑processing service must read WMF files from a directory and output them in several formats without writing separate conversion scripts for each format.
 */
