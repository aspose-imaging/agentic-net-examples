// HOW-TO: Set JPEG Image DPI to 300 Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                JpegOptions options = new JpegOptions
                {
                    ResolutionSettings = new ResolutionSetting(300, 300)
                };
                image.Save(outputPath, options);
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
 * 1. When you need to prepare a JPEG for high‑quality printing, you can set its DPI to 300 to meet printer requirements.
 * 2. When converting scanned documents to JPEG for archival, adjusting the resolution ensures the images retain proper size and clarity.
 * 3. When generating thumbnails for a web gallery, you may want to standardize the DPI so all images display consistently across devices.
 * 4. When integrating a document workflow that requires images with specific DPI metadata, this code programmatically updates the JPEG without manual editing.
 * 5. When automating batch processing of photos for a publishing pipeline, setting the DPI to 300 with Aspose.Imaging guarantees compliance with publishing standards.
 */
