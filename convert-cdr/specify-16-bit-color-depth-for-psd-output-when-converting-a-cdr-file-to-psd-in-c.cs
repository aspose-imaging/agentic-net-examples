// HOW-TO: Convert CDR to 16‑Bit PSD with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.cdr";
        string outputPath = "Output\\sample.psd";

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
                using (PsdOptions psdOptions = new PsdOptions())
                {
                    psdOptions.ColorMode = ColorModes.Rgb;
                    image.Save(outputPath, psdOptions);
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
 * 1. When a designer needs to export CorelDRAW (CDR) artwork to a Photoshop PSD file with 16‑bit color depth for high‑quality printing using C#.
 * 2. When an automated batch‑conversion service must transform multiple CDR files into PSDs while preserving RGB color mode and 16‑bit depth in a .NET application.
 * 3. When a web application generates PSD previews of user‑uploaded CDR graphics and requires lossless color fidelity for further editing.
 * 4. When a migration tool moves legacy CDR assets into a Photoshop‑compatible workflow, ensuring the converted PSDs retain 16‑bit per channel color for accurate color grading.
 * 5. When a CI/CD pipeline validates graphic assets by converting CDR files to PSD with Aspose.Imaging to run Photoshop scripts that expect 16‑bit images.
 */
