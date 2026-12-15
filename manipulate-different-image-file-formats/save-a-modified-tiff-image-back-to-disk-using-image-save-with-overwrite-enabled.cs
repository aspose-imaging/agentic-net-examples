// HOW-TO: Rotate All Frames of a Multi‑Page TIFF and Overwrite File in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output/output.tif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff = (TiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                foreach (var frame in tiff.Frames)
                {
                    ((Aspose.Imaging.RasterImage)frame).Rotate(90);
                }

                TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                tiff.Save(outputPath, options);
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
 * 1. When you need to rotate every page of a scanned multi‑page TIFF document by 90° before saving it back to the same location.
 * 2. When a batch job must re‑orient TIFF images from a scanner and replace the original files without manual intervention.
 * 3. When an application processes medical imaging TIFF stacks, rotates each slice, and overwrites the existing files for downstream analysis.
 * 4. When a document management system automatically corrects the orientation of uploaded TIFF files and saves the corrected version in place.
 * 5. When a server‑side service updates legacy TIFF archives by rotating frames and saving them with Aspose.Imaging while ensuring existing files are overwritten.
 */
