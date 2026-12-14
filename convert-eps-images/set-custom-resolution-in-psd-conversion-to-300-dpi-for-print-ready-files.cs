// HOW-TO: Convert JPEG to PSD with 300 DPI Resolution in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = Path.Combine("Input", "sample.jpg");
            string outputPath = Path.Combine("Output", "sample.psd");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (var options = new PsdOptions())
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
 * 1. When you need to generate print‑ready Photoshop files from web‑optimized JPEGs, setting the PSD to 300 DPI ensures the output meets professional printing standards.
 * 2. When an e‑commerce platform must provide high‑resolution product mockups, converting product photos to PSD with a custom DPI allows designers to edit them without losing quality.
 * 3. When a publishing workflow requires converting source images to layered PSD files for layout software, specifying 300 DPI guarantees correct scaling for magazine pages.
 * 4. When automating batch processing of marketing assets, using Aspose.Imaging in C# to set the resolution during JPEG‑to‑PSD conversion saves manual resizing steps.
 * 5. When a digital asset management system needs to store images at print‑ready resolution, the code creates PSD files with the required DPI directly from existing JPEG files.
 */
