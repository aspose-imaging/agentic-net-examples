// HOW-TO: Extract Each Frame From Multi‑Page TIFF and Save As BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.tif";
            string outputDir = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                int frameIndex = 0;
                foreach (TiffFrame frame in tiff.Frames)
                {
                    string outputPath = Path.Combine(outputDir, $"frame_{frameIndex}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    BmpOptions bmpOptions = new BmpOptions();
                    frame.Save(outputPath, bmpOptions);
                    frameIndex++;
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
 * 1. When you need to convert every page of a scanned multi‑page TIFF document into separate BMP files for legacy Windows applications.
 * 2. When a batch process must extract individual frames from a TIFF image to feed into a bitmap‑based OCR engine.
 * 3. When you want to archive each TIFF frame as an uncompressed BMP to preserve pixel data for medical imaging analysis.
 * 4. When a reporting tool requires BMP thumbnails of each page from a multi‑page TIFF for inclusion in PDF summaries.
 * 5. When a migration script has to split a multi‑frame TIFF into separate BMP images before uploading them to a content‑management system that only accepts BMP format.
 */
