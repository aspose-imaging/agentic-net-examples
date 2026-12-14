// HOW-TO: Convert Single Page CDR To High Quality JPG In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.cdr";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new JpegOptions
                {
                    Quality = 100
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
 * 1. When a developer needs to generate a printable JPEG preview of a CorelDRAW (CDR) illustration for web display.
 * 2. When an automated pipeline must convert single‑page CDR assets into high‑resolution JPEGs for email newsletters.
 * 3. When a desktop application requires extracting a CDR diagram and saving it as a maximum‑quality JPEG for archival.
 * 4. When a batch job processes design files and needs to ensure the output JPEG retains full quality for client review.
 * 5. When integrating Aspose.Imaging into a C# service that transforms vector CDR files into raster JPEGs for thumbnail generation.
 */
