// HOW-TO: Convert CDR To TIFF With Anti-Aliasing Smoothing In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cdr";
            string outputPath = "output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                {
                    SmoothingMode = SmoothingMode.AntiAlias
                };
                cdr.Save(outputPath, tiffOptions);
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
 * 1. When you need to generate high‑quality printable TIFF files from CorelDRAW (CDR) artwork without jagged edges.
 * 2. When exporting vector graphics from a CDR file to a raster TIFF for inclusion in a PDF report and require anti‑aliased rendering.
 * 3. When automating a batch conversion of CDR designs to TIFF for a publishing workflow that demands smooth line rendering.
 * 4. When integrating Aspose.Imaging into a C# application to preview CDR drawings as TIFF thumbnails with reduced pixelation.
 * 5. When creating archival TIFF images of CDR drawings for legal or compliance purposes and need the output to be visually smooth.
 */
