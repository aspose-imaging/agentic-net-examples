// HOW-TO: Check and Align Horizontal and Vertical DPI of a TIFF in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.tif";
            string outputPath = "output\\output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage image = (TiffImage)Image.Load(inputPath))
            {
                var frame = image.Frames[0];
                double hDpiBefore = frame.HorizontalResolution;
                double vDpiBefore = frame.VerticalResolution;
                Console.WriteLine($"Before alignment: Horizontal DPI = {hDpiBefore}, Vertical DPI = {vDpiBefore}");

                image.AlignResolutions();

                var frameAfter = image.Frames[0];
                double hDpiAfter = frameAfter.HorizontalResolution;
                double vDpiAfter = frameAfter.VerticalResolution;
                Console.WriteLine($"After alignment: Horizontal DPI = {hDpiAfter}, Vertical DPI = {vDpiAfter}");

                image.Save(outputPath);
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
 * 1. When preparing scanned documents for high‑quality printing, a developer can use this code to ensure the TIFF’s horizontal and vertical DPI are identical, preventing distortion.
 * 2. When importing TIFF images into a document management system, the code helps normalize resolution metadata so all pages display at the same scale.
 * 3. When converting multi‑resolution TIFF files for archival, aligning DPI guarantees consistent image size across different viewing applications.
 * 4. When performing batch image processing on scanned maps, the snippet validates and corrects DPI mismatches before further analysis.
 * 5. When troubleshooting printing issues caused by mismatched DPI values, a developer can compare the before‑and‑after metadata to confirm that AlignResolutions fixed the problem.
 */
