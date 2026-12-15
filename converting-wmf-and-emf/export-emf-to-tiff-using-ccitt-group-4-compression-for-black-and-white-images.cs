// HOW-TO: Export EMF to TIFF with CCITT Group 4 Compression in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.emf";
            string outputPath = "Output\\sample.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image emfImage = Image.Load(inputPath))
            {
                using (var tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                {
                    tiffOptions.Compression = TiffCompressions.CcittFax4;
                    tiffOptions.BitsPerSample = new ushort[] { 1 };
                    tiffOptions.Photometric = TiffPhotometrics.MinIsWhite;

                    var vectorOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = emfImage.Width,
                        PageHeight = emfImage.Height
                    };
                    tiffOptions.VectorRasterizationOptions = vectorOptions;

                    emfImage.Save(outputPath, tiffOptions);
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
 * 1. When a developer needs to convert vector EMF drawings into high‑compression black‑and‑white TIFF files for fax or archival storage.
 * 2. When an application must generate printable documents from EMF logos and ensure the output meets CCITT Group 4 standards for scanners.
 * 3. When a workflow requires rasterizing EMF charts into 1‑bit TIFF images to reduce file size while preserving sharp edges.
 * 4. When integrating with legacy systems that only accept monochrome TIFFs, developers can use this code to transform EMF assets on the fly.
 * 5. When creating batch processing tools that convert multiple EMF files to TIFF with consistent photometric settings for document management.
 */
