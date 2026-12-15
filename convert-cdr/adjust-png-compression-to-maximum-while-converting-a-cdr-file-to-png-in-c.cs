// HOW-TO: Convert CorelDRAW CDR to PNG with Maximum Compression in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.cdr";
            string outputPath = "Output/sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdrImage = (CdrImage)Image.Load(inputPath))
            {
                using (PngOptions options = new PngOptions())
                {
                    options.PngCompressionLevel = PngCompressionLevel.ZipLevel9;
                    cdrImage.Save(outputPath, options);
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
 * 1. When a developer needs to generate web‑ready PNG thumbnails from CorelDRAW CDR files while keeping the file size as small as possible.
 * 2. When an application must archive vector designs as lossless PNG images with the highest ZIP compression to save storage space.
 * 3. When a batch conversion tool converts multiple CDR assets to PNG for inclusion in a mobile app that requires optimized image payloads.
 * 4. When a reporting system extracts graphics from CDR documents and saves them as PNGs with maximum compression for email attachments.
 * 5. When a CI/CD pipeline validates design assets by converting CDR files to compressed PNGs to ensure consistent visual quality across environments.
 */
