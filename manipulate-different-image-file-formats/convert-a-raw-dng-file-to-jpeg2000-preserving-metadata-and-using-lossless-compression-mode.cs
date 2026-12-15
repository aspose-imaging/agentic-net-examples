// HOW-TO: Convert DNG RAW Image to Lossless JPEG2000 in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dng;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.dng";
        string outputPath = "output/output.jp2";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DngImage dng = (DngImage)Image.Load(inputPath))
            {
                Jpeg2000Options options = new Jpeg2000Options();
                dng.Save(outputPath, options);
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
 * 1. When a photography workflow requires archiving RAW DNG files as lossless JPEG2000 while keeping EXIF metadata for future editing.
 * 2. When a web service must deliver high‑quality preview images from DNG uploads without sacrificing original metadata.
 * 3. When a digital asset management system needs to standardize diverse RAW formats into JPEG2000 for efficient storage and retrieval.
 * 4. When a scientific imaging application converts camera RAW captures to JPEG2000 to maintain pixel fidelity and embed acquisition metadata.
 * 5. When a mobile app processes user‑taken DNG photos and saves them as JPEG2000 to reduce file size while preserving lossless quality and metadata.
 */
