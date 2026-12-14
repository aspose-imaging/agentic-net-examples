// HOW-TO: Convert CMX to Progressive JPEG in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/sample.cmx";
        string outputPath = "Output/sample.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.CompressionType = JpegCompressionMode.Progressive;
                    image.Save(outputPath, jpegOptions);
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
 * 1. When a legacy CorelDRAW CMX file needs to be displayed on a website, converting it to a progressive JPEG reduces page load time while preserving visual quality.
 * 2. When an automated batch process must transform CMX assets into web‑friendly JPEGs for a digital asset management system, using Aspose.Imaging ensures reliable conversion in C#.
 * 3. When a mobile app requires smaller image downloads, converting CMX to a progressive JPEG enables the image to render gradually as the data arrives.
 * 4. When integrating a document workflow that receives CMX diagrams, converting them to progressive JPEGs allows downstream services that only support JPEG to process the images.
 * 5. When generating thumbnails for CMX drawings in a C# application, saving them as progressive JPEGs provides faster preview loading and better compression.
 */
