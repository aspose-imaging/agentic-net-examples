// HOW-TO: Convert JPEG to CMYK Color Space and Save with Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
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
        try
        {
            string inputPath = "Input\\sample.jpg";
            string outputPath = "Output\\sample_cmyk.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var jpegOptions = new JpegOptions
                {
                    ColorType = JpegCompressionColorMode.Cmyk
                };
                image.Save(outputPath, jpegOptions);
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
 * 1. When preparing images for professional printing you need to convert RGB JPEGs to CMYK to ensure accurate color reproduction.
 * 2. When integrating a .NET application with a workflow that requires all uploaded photos to be stored in CMYK JPEG format for downstream publishing systems.
 * 3. When validating color profile conversions, you can load a JPEG, change its ColorType to CMYK, and save it to compare the results.
 * 4. When migrating a legacy image library to use Aspose.Imaging, you may need to programmatically change JPEG color modes without manual editing.
 * 5. When building an automated batch process that converts user‑submitted JPEGs to CMYK before sending them to a print‑on‑demand service.
 */
