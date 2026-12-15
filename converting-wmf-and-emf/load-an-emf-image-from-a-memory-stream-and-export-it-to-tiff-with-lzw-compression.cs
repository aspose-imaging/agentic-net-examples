// HOW-TO: Convert EMF to TIFF with LZW Compression in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output\\output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var ms = new MemoryStream(File.ReadAllBytes(inputPath)))
            {
                using (Image image = Image.Load(ms))
                {
                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    tiffOptions.Compression = TiffCompressions.Lzw;

                    image.Save(outputPath, tiffOptions);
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
 * 1. When you need to archive vector graphics from legacy Windows Metafiles as loss‑less TIFF files for long‑term storage.
 * 2. When a reporting system generates EMF charts that must be embedded in TIFF‑based PDFs with LZW compression to reduce file size.
 * 3. When a batch process converts user‑uploaded EMF logos into TIFF images for printing workflows that require LZW‑compressed TIFF.
 * 4. When you want to load an EMF image from a byte array or network stream and save it as a compressed TIFF without writing the original file to disk.
 * 5. When integrating Aspose.Imaging in a C# application to transform EMF icons into TIFF thumbnails while preserving quality with LZW compression.
 */
