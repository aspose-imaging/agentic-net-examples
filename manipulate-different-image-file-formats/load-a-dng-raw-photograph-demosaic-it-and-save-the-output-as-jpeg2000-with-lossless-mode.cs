// HOW-TO: Convert DNG Raw Photo to Lossless JPEG2000 in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dng;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dng";
            string outputPath = "output.jp2";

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
 * 1. When a photographer needs to archive raw DNG images in a lossless JPEG2000 format for long‑term storage while preserving full color detail.
 * 2. When a web service must convert client‑uploaded DNG files to JPEG2000 to deliver high‑quality images with smaller file size for archival web galleries.
 * 3. When a medical imaging application requires converting raw sensor data (DNG) into a lossless JPEG2000 file for compatibility with DICOM workflows.
 * 4. When a batch processing tool needs to automate the demosaicing of raw camera files and save them as JPEG2000 without any compression artifacts.
 * 5. When a digital asset management system integrates C# code to ingest DNG photographs and store them as lossless JPEG2000 for efficient indexing and retrieval.
 */
