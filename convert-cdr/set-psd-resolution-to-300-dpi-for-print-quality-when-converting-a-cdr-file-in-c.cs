// HOW-TO: Convert CDR to PSD with 300 DPI Resolution in C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.cdr");
            string outputPath = Path.Combine("Output", "sample.psd");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PsdOptions options = new PsdOptions())
                {
                    options.ResolutionSettings = new ResolutionSetting(300, 300);
                    image.Save(outputPath, options);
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
 * 1. When a developer needs to generate print‑ready PSD files from CorelDRAW (CDR) assets and must ensure the output has a 300 DPI resolution for high‑quality printing.
 * 2. When automating a workflow that converts legacy CDR designs into Photoshop PSD files while preserving the required DPI for magazine or brochure production.
 * 3. When building a server‑side service that receives CDR uploads and returns PSD files sized for professional print pipelines, requiring explicit DPI settings.
 * 4. When integrating Aspose.Imaging into a C# application to batch‑process multiple CDR files into PSD format with consistent 300 DPI for consistent layout across different print vendors.
 * 5. When creating a desktop utility that lets designers export their CorelDRAW artwork to PSD with exact print resolution, avoiding manual DPI adjustments in Photoshop.
 */
