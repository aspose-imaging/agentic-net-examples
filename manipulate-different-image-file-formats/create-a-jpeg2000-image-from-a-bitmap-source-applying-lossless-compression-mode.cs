// HOW-TO: Convert BMP to JPEG2000 with Lossless Compression in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\source.bmp";
            string outputPath = "Output\\result.jp2";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                Jpeg2000Options options = new Jpeg2000Options();
                image.Save(outputPath, options);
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
 * 1. When you need to archive high‑resolution BMP scans as lossless JPEG2000 files to reduce storage while preserving pixel‑perfect quality.
 * 2. When converting legacy bitmap assets for a web application that requires JPEG2000 support for faster loading without quality loss.
 * 3. When preparing images for medical or scientific analysis where lossless compression is mandatory and JPEG2000 is the preferred format.
 * 4. When migrating a digital library’s BMP collection to a standardized JPEG2000 format for long‑term preservation and interoperability.
 * 5. When integrating image processing pipelines that read BMP files and output JPEG2000 for downstream tools that only accept lossless JP2 images.
 */
