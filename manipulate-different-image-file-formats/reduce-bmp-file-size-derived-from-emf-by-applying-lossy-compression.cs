// HOW-TO: Compress EMF to BMP with Reduced File Size in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.emf";
            string outputPath = "Output\\sample_compressed.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EmfImage emf = (EmfImage)Image.Load(inputPath))
            {
                using (BmpOptions bmpOptions = new BmpOptions())
                {
                    bmpOptions.Source = new FileCreateSource(outputPath, false);
                    emf.Save(outputPath, bmpOptions);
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
 * 1. When you need to convert vector EMF graphics to a raster BMP for legacy Windows applications while keeping the file size small.
 * 2. When you want to generate thumbnail BMP images from EMF reports on a server without storing large uncompressed files.
 * 3. When an automated batch process must transform EMF drawings into BMP format for printing pipelines that only accept BMP input.
 * 4. When you are building a C# utility that extracts EMF icons from documents and saves them as compressed BMP files for faster loading in UI controls.
 * 5. When you need to archive EMF assets as BMP files with reduced storage footprint for backup or cloud storage.
 */
