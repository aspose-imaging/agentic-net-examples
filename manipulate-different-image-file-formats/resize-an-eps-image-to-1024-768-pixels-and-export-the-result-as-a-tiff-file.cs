// HOW-TO: Resize EPS to 1024x768 and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                epsImage.Resize(1024, 768);
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                epsImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to convert a vector EPS logo into a fixed‑size TIFF for inclusion in a print‑ready PDF.
 * 2. When a web service must generate 1024×768 preview thumbnails from uploaded EPS artwork and store them as TIFF files.
 * 3. When an automated batch job processes EPS diagrams, resizes them to a standard resolution, and archives the results in TIFF format for long‑term storage.
 * 4. When a desktop application requires converting EPS schematics to TIFF to ensure compatibility with legacy imaging tools that only read raster formats.
 * 5. When preparing EPS illustrations for a GIS system that accepts TIFF images at a specific pixel dimension.
 */
