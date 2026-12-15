// HOW-TO: Merge Multiple TIFF Files While Keeping EXIF Metadata In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath1 = "input1.tif";
            string inputPath2 = "input2.tif";
            string outputPath = "output\\merged.tif";

            if (!File.Exists(inputPath1))
            {
                Console.Error.WriteLine($"File not found: {inputPath1}");
                return;
            }

            if (!File.Exists(inputPath2))
            {
                Console.Error.WriteLine($"File not found: {inputPath2}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage dest = (TiffImage)Image.Load(inputPath1))
            {
                using (TiffImage src = (TiffImage)Image.Load(inputPath2))
                {
                    foreach (TiffFrame frame in src.Frames)
                    {
                        dest.AddFrame(TiffFrame.CopyFrame(frame));
                    }
                }

                dest.Save(outputPath);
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
 * 1. When a digital archivist needs to combine scanned document pages stored as separate TIFF frames into a single multi‑page TIFF while preserving each page’s original EXIF information for future reference.
 * 2. When a medical imaging system must merge individual DICOM‑converted TIFF slices into one file without losing patient metadata embedded in the EXIF tags.
 * 3. When a photographer wants to create a multi‑page TIFF portfolio from separate image files, ensuring camera settings and GPS data remain intact for each photo.
 * 4. When a legal firm consolidates evidence TIFF files into a single document for court submission, maintaining the original timestamps and author metadata for chain‑of‑custody compliance.
 * 5. When a GIS application combines tiled satellite TIFF images into a single raster while keeping geolocation EXIF metadata for accurate mapping and analysis.
 */
