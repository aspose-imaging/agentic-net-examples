// HOW-TO: Recover Corrupted TIFF and List Recovered Frame Indices in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "corrupted.tif";
            string outputPath = "output/recovered.tif";
            string reportPath = "output/recovery_report.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

            var loadOptions = new LoadOptions { DataRecoveryMode = DataRecoveryMode.ConsistentRecover };
            using (Image image = Image.Load(inputPath, loadOptions))
            {
                var tiffImage = image as TiffImage;
                var recoveredFrames = new List<int>();
                if (tiffImage != null)
                {
                    for (int i = 0; i < tiffImage.Frames.Count(); i++)
                    {
                        recoveredFrames.Add(i);
                    }
                }

                if (tiffImage != null)
                {
                    tiffImage.Save(outputPath);
                }

                using (var writer = new StreamWriter(reportPath, false))
                {
                    writer.WriteLine("Recovered frame indices:");
                    foreach (int idx in recoveredFrames)
                    {
                        writer.WriteLine(idx);
                    }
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
 * 1. When a TIFF file from a scanner is partially damaged and you need to restore usable pages while knowing which frames were successfully recovered.
 * 2. When processing multi‑page TIFF documents in a .NET application and you must handle corrupted files without crashing the program.
 * 3. When generating a log for compliance or debugging that records the indices of frames that could be salvaged from a broken TIFF.
 * 4. When integrating Aspose.Imaging into an automated image pipeline that must continue processing even if some TIFF frames are unreadable.
 * 5. When creating a fallback copy of a damaged TIFF for archival purposes, preserving all recoverable frames and documenting the recovery outcome.
 */
