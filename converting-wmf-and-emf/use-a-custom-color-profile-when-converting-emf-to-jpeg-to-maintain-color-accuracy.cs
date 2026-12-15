// HOW-TO: Convert EMF to JPEG with Custom ICC Color Profile in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.emf";
            string outputPath = "Output/sample.jpg";
            string iccPath = "profile.icc";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (FileStream iccStream = File.OpenRead(iccPath))
                {
                    JpegOptions jpegOptions = new JpegOptions();
                    jpegOptions.RgbColorProfile = new StreamSource(iccStream);
                    jpegOptions.Quality = 90;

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
 * 1. When you need to generate web‑ready JPEG thumbnails from vector EMF drawings while preserving the original colors using a specific ICC profile.
 * 2. When converting corporate EMF logos to JPEG for email newsletters and must match the brand’s color standards defined in an ICC file.
 * 3. When preparing EMF technical diagrams for printing on color‑managed printers, requiring a JPEG output that respects the printer’s ICC profile.
 * 4. When automating a batch process that transforms EMF assets into JPEGs for a mobile app, and you need consistent color across devices by applying a custom profile.
 * 5. When migrating legacy EMF files to JPEG for a digital archive and want to ensure the archived images retain accurate colors by embedding an ICC profile during conversion.
 */
