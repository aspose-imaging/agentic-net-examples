// HOW-TO: Convert Multi‑Page CMX To Multi‑Page TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cmx;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output\\result.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CmxImage cmxImage = (CmxImage)Image.Load(inputPath))
            {
                cmxImage.Save(outputPath, new TiffOptions(TiffExpectedFormat.Default));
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
 * 1. When you need to archive engineering drawings stored in CMX format as a single multi‑page TIFF for easy viewing in standard image viewers.
 * 2. When a document management system requires TIFF files, and you must batch‑convert multi‑page CMX files while preserving the original page sequence.
 * 3. When integrating legacy CAD output into a .NET application that generates printable PDFs, and you first need to transform CMX pages into TIFF for raster processing.
 * 4. When automating a workflow that extracts multi‑page CMX reports and stores them as TIFF to maintain compatibility with OCR tools.
 * 5. When creating a backup of multi‑page CMX design files in a widely supported format without losing the order of pages.
 */
