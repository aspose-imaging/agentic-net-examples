// HOW-TO: Convert WebP to BMP and Then to LZW Compressed TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = Path.Combine("Input", "input.webp");
        string bmpPath = Path.Combine("Output", "temp.bmp");
        string tiffPath = Path.Combine("Output", "output.tiff");

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(bmpPath));
        Directory.CreateDirectory(Path.GetDirectoryName(tiffPath));

        try
        {
            using (Image webpImage = Image.Load(inputPath))
            {
                webpImage.Save(bmpPath, new BmpOptions());
            }

            using (Image bmpImage = Image.Load(bmpPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.Compression = TiffCompressions.Lzw;
                bmpImage.Save(tiffPath, tiffOptions);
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
 * 1. When you need to archive WebP graphics in a lossless TIFF format for printing or long‑term storage.
 * 2. When a legacy system only accepts BMP files, but the final output must be a compressed TIFF for downstream processing.
 * 3. When converting web‑optimized images to a format compatible with GIS or medical imaging software that requires LZW‑compressed TIFF.
 * 4. When you want to create a BMP intermediate to preserve pixel data before applying TIFF‑specific compression options in C#.
 * 5. When automating a batch workflow that transforms user‑uploaded WebP pictures into high‑quality TIFF files for archival databases.
 */
