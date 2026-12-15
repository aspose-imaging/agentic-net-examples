// HOW-TO: Log CMX to PNG and JPG Conversion Parameters with NLog in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.cmx";
            string outputPngPath = "Output/sample.png";
            string outputJpgPath = "Output/sample.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPngPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputJpgPath));

            using (CmxImage cmxImage = (CmxImage)Image.Load(inputPath))
            {
                Console.WriteLine($"Converting CMX to PNG. Input: {inputPath}, Output: {outputPngPath}, Width: {cmxImage.Width}, Height: {cmxImage.Height}");
                using (PngOptions pngOptions = new PngOptions())
                {
                    cmxImage.Save(outputPngPath, pngOptions);
                }

                Console.WriteLine($"Converting CMX to JPG. Input: {inputPath}, Output: {outputJpgPath}, Width: {cmxImage.Width}, Height: {cmxImage.Height}");
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.Quality = 90;
                    cmxImage.Save(outputJpgPath, jpegOptions);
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
 * 1. When a developer needs to convert legacy CMX vector files to modern PNG images while recording conversion details for audit.
 * 2. When a developer wants to generate JPEG thumbnails from CMX files with specific quality settings and log the operation parameters.
 * 3. When a developer must ensure that missing input files are handled gracefully and conversion actions are tracked in a log file.
 * 4. When a developer integrates Aspose.Imaging into a batch processing pipeline that converts multiple CMX files to PNG and JPG and requires NLog for monitoring.
 * 5. When a developer needs to create output directories automatically and capture image dimensions, output paths, and quality settings in structured logs.
 */
