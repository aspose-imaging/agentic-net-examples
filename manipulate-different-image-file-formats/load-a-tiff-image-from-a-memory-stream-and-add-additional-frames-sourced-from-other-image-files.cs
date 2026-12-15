// HOW-TO: Load TIFF From MemoryStream and Append Frames From Other Images In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseTiffPath = "input.tif";
            string outputPath = "output/output.tif";
            string framePath1 = "frame1.tif";
            string framePath2 = "frame2.tif";

            if (!File.Exists(baseTiffPath)) { Console.Error.WriteLine($"File not found: {baseTiffPath}"); return; }
            if (!File.Exists(framePath1)) { Console.Error.WriteLine($"File not found: {framePath1}"); return; }
            if (!File.Exists(framePath2)) { Console.Error.WriteLine($"File not found: {framePath2}"); return; }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            byte[] baseBytes = File.ReadAllBytes(baseTiffPath);
            using (MemoryStream ms = new MemoryStream(baseBytes))
            using (TiffImage baseTiff = (TiffImage)Aspose.Imaging.Image.Load(ms))
            {
                using (TiffImage src1 = (TiffImage)Aspose.Imaging.Image.Load(framePath1))
                {
                    TiffFrame copy1 = TiffFrame.CopyFrame(src1.ActiveFrame);
                    baseTiff.AddFrame(copy1);
                }

                using (TiffImage src2 = (TiffImage)Aspose.Imaging.Image.Load(framePath2))
                {
                    TiffFrame copy2 = TiffFrame.CopyFrame(src2.ActiveFrame);
                    baseTiff.AddFrame(copy2);
                }

                baseTiff.Save(outputPath);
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
 * 1. When you need to combine multiple single‑page TIFF files into a multi‑page TIFF without writing the base image to disk first.
 * 2. When you are processing scanned documents stored in memory and must add extra pages from separate files before saving.
 * 3. When a web service receives a TIFF as a byte array and must dynamically attach additional frames supplied as separate image files.
 * 4. When you want to create a multi‑page TIFF report by loading a template TIFF from a stream and programmatically inserting chart images as new frames.
 * 5. When you are building a batch conversion tool that merges existing TIFF pages with new pages while keeping the original file in memory to reduce I/O overhead.
 */
