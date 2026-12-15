// HOW-TO: Apply Floyd Steinberg Dithering to CDR and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.cdr";
        string outputPath = "output.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    TiffOptions rasterOptions = new TiffOptions(TiffExpectedFormat.Default);
                    rasterOptions.VectorRasterizationOptions = new CdrRasterizationOptions
                    {
                        PageWidth = cdr.Width,
                        PageHeight = cdr.Height
                    };
                    cdr.Save(ms, rasterOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        raster.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                        TiffOptions saveOptions = new TiffOptions(TiffExpectedFormat.Default);
                        raster.Save(outputPath, saveOptions);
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
 * 1. When converting a CorelDRAW (CDR) illustration to a high‑contrast black‑and‑white TIFF for printing or archival.
 * 2. When needing to reduce file size of a CDR page by applying Floyd‑Steinberg dithering before saving as TIFF.
 * 3. When preparing scanned‑style output from vector CDR graphics for OCR engines that require TIFF input.
 * 4. When automating batch processing of CDR files to generate dithered TIFF images for web publishing.
 * 5. When integrating Aspose.Imaging into a .NET workflow to rasterize vector drawings and apply dithering for legacy document systems.
 */
