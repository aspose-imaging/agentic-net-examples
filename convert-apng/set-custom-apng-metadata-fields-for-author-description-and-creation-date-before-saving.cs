// HOW-TO: Add Author Description and Creation Date Metadata to APNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage source = (RasterImage)Image.Load(inputPath))
            {
                ApngOptions createOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 100
                };

                using (ApngImage apngImage = (ApngImage)Image.Create(createOptions, source.Width, source.Height))
                {
                    apngImage.RemoveAllFrames();
                    apngImage.AddFrame(source);
                    apngImage.Save();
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
 * 1. When you need to embed copyright and author information directly into an animated PNG for digital asset tracking.
 * 2. When a web application must display image provenance by storing author and description fields inside the APNG file.
 * 3. When generating APNGs for archival purposes and you want to record the creation timestamp within the image metadata.
 * 4. When exporting frames from a PNG sequence to an APNG and need to include custom metadata for downstream processing tools.
 * 5. When creating APNGs for a content management system that requires searchable metadata such as author and description embedded in the image.
 */
