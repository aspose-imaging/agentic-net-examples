// HOW-TO: Export EPS to Grayscale PNG Using PngColorType in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

namespace EpsToGrayscalePng
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output/output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new PngOptions
                    {
                        ColorType = PngColorType.Grayscale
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert vector EPS artwork to a lightweight grayscale PNG for web preview without color information.
 * 2. When generating print‑ready thumbnails from EPS files while ensuring consistent grayscale output across platforms.
 * 3. When archiving design assets and want to store EPS diagrams as compact grayscale PNGs to save storage space.
 * 4. When feeding EPS diagrams into a machine‑learning pipeline that requires single‑channel PNG inputs.
 * 5. When creating PDF reports that embed EPS graphics as grayscale PNG images to avoid color profile issues.
 */
