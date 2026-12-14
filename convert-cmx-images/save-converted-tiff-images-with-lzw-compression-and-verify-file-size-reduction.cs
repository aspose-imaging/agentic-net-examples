// HOW-TO: Compress TIFF with LZW and Check Size Reduction in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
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
        try
        {
            string inputPath = "Input/sample.tif";
            string outputPath = "Output/sample_lzw.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            long originalSize = new FileInfo(inputPath).Length;

            using (Image image = Image.Load(inputPath))
            {
                using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                {
                    tiffOptions.Compression = TiffCompressions.Lzw;
                    image.Save(outputPath, tiffOptions);
                }
            }

            long newSize = new FileInfo(outputPath).Length;

            Console.WriteLine($"Original size: {originalSize} bytes");
            Console.WriteLine($"Compressed size: {newSize} bytes");
            if (newSize < originalSize)
                Console.WriteLine("File size reduced.");
            else
                Console.WriteLine("File size not reduced.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to reduce the storage size of high‑resolution TIFF scans for archival while preserving lossless quality, you can use this code to apply LZW compression and verify the savings.
 * 2. When preparing TIFF images for faster download on a web portal, the snippet lets you compress the files with LZW and confirm that the resulting size is smaller than the original.
 * 3. When integrating Aspose.Imaging into a document‑management workflow, you can automatically compress incoming TIFF documents and log whether the compression actually reduced the file size.
 * 4. When working with medical or satellite TIFF imagery that must remain lossless, this example shows how to apply LZW compression in C# and ensure the image size meets storage constraints.
 * 5. When building a batch‑processing tool that validates image optimization, the code demonstrates loading a TIFF, saving it with LZW, and programmatically checking the size difference.
 */
