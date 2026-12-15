// HOW-TO: Create 150x150 JPEG Thumbnail from DNG Image in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Dng;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.dng";
        string outputPath = "output/output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (DngImage dng = (DngImage)Aspose.Imaging.Image.Load(inputPath))
            {
                dng.Resize(150, 150, Aspose.Imaging.ResizeType.NearestNeighbourResample);
                JpegOptions jpegOptions = new JpegOptions
                {
                    Quality = 90
                };
                dng.Save(outputPath, jpegOptions);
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
 * 1. When a photo‑sharing website needs to display fast previews of raw DNG photos, this code creates a small JPEG thumbnail.
 * 2. When a desktop application imports camera RAW files and must generate 150 × 150 previews for its file explorer, the snippet resizes and converts the DNG to JPEG.
 * 3. When an e‑commerce platform wants to show product images taken in RAW format as lightweight thumbnails on product listings, the code produces the required JPEG preview.
 * 4. When a mobile app synchronizes RAW images to the cloud and requires low‑resolution thumbnails for bandwidth‑friendly browsing, this routine creates the 150 px thumbnail.
 * 5. When a batch‑processing script needs to convert a folder of DNG files into uniform JPEG thumbnails for a digital asset management system, the example demonstrates the necessary steps.
 */
