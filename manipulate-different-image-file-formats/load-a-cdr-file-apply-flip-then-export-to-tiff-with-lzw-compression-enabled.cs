// HOW-TO: Convert CorelDRAW CDR to LZW Compressed TIFF with Horizontal Flip in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.cdr";
        string outputPath = "output/output.tif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
            tiffOptions.Compression = TiffCompressions.Lzw;

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                cdr.RotateFlip(RotateFlipType.RotateNoneFlipX);
                cdr.Save(outputPath, tiffOptions);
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
 * 1. When you need to display a CorelDRAW illustration on a web page that only supports TIFF images and you want to reduce file size with LZW compression while mirroring the image horizontally.
 * 2. When an archival system requires all graphics to be stored as lossless TIFF files and the original CDR files must be flipped before archiving.
 * 3. When a printing workflow expects TIFF input with LZW compression and the design created in CorelDRAW must be mirrored to match the press layout.
 * 4. When migrating legacy CDR assets to a document management platform that only accepts TIFF, and you need to apply a horizontal flip to correct orientation.
 * 5. When generating thumbnails for a digital asset library by converting CDR files to compressed TIFFs with a flip to maintain consistent visual direction.
 */
