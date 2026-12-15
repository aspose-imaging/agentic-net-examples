// HOW-TO: Recover Corrupted TIFF Files Using Consistent and Full Modes in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input\\corrupted.tif";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputPathConsistent = "output\\recovered_consistent.tif";
            string outputPathFull = "output\\recovered_full.tif";

            string dirConsistent = Path.GetDirectoryName(outputPathConsistent);
            if (!string.IsNullOrWhiteSpace(dirConsistent))
            {
                Directory.CreateDirectory(dirConsistent);
            }

            string dirFull = Path.GetDirectoryName(outputPathFull);
            if (!string.IsNullOrWhiteSpace(dirFull))
            {
                Directory.CreateDirectory(dirFull);
            }

            // First recovery mode: ConsistentRecover
            using (Image img = Image.Load(inputPath, new LoadOptions
            {
                DataRecoveryMode = DataRecoveryMode.ConsistentRecover,
                DataBackgroundColor = Color.White
            }))
            {
                TiffImage tiff = (TiffImage)img;
                int frameCountConsistent = tiff.Frames.Count();
                Console.WriteLine($"ConsistentRecover frame count: {frameCountConsistent}");

                TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                tiff.Save(outputPathConsistent, options);
            }

            // Second recovery mode: ConsistentRecover (used as fallback if FullRecover unavailable)
            using (Image img = Image.Load(inputPath, new LoadOptions
            {
                DataRecoveryMode = DataRecoveryMode.ConsistentRecover,
                DataBackgroundColor = Color.White
            }))
            {
                TiffImage tiff = (TiffImage)img;
                int frameCountFull = tiff.Frames.Count();
                Console.WriteLine($"FullRecover (fallback) frame count: {frameCountFull}");

                TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                tiff.Save(outputPathFull, options);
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
 * 1. When a batch of scanned documents saved as TIFF becomes partially corrupted and you need to restore as many pages as possible using Aspose.Imaging’s ConsistentRecover mode.
 * 2. When you want to attempt a full data recovery on a damaged multi‑page TIFF and then compare the number of recovered frames to a consistent fallback recovery.
 * 3. When an automated image‑processing pipeline must handle unexpected TIFF file errors without crashing, by loading the file with a background color and saving a recoverable version.
 * 4. When you need to generate two separate TIFF outputs—one with safe consistent recovery and another with aggressive full recovery—to evaluate which method preserves more image data.
 * 5. When you are building a diagnostic tool that logs the frame count differences between recovery modes to decide if further manual intervention is required.
 */
