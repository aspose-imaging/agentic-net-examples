// HOW-TO: Increase DNG Image Brightness By 20% And Save As JPEG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dng;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        string inputPath = "input.dng";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (DngImage dngImage = (DngImage)Image.Load(inputPath))
            {
                // Increase brightness by approximately 20% (51 out of 255)
                dngImage.AdjustBrightness(51);
                dngImage.Save(outputPath, new JpegOptions());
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
 * 1. When a photographer needs to batch‑process raw DNG files, boost their exposure, and output JPEGs for web publishing.
 * 2. When an e‑commerce platform receives product photos in DNG format and must brighten them before converting to JPEG thumbnails.
 * 3. When a scientific imaging application wants to enhance the visibility of raw sensor data and store the result as a compressed JPEG.
 * 4. When a mobile app backend receives raw camera captures, needs to adjust brightness programmatically, and deliver JPEGs to client devices.
 * 5. When a digital archivist wants to preserve raw DNG files while creating brighter JPEG previews for quick browsing.
 */
