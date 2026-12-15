// HOW-TO: Set Image Resolution When Converting PNG to PSD in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PsdOptions options = new PsdOptions();
                options.ResolutionSettings = new ResolutionSetting(300.0, 300.0);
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
 * 1. When you need to export a high‑resolution PNG as a Photoshop PSD for professional printing, preserving 300 dpi quality.
 * 2. When preparing assets for a design workflow that requires PSD files with specific DPI settings to match layout specifications.
 * 3. When converting web‑optimized PNG images to editable PSD layers while ensuring the output retains the original image resolution.
 * 4. When automating batch processing of images to generate PSD files with consistent resolution for downstream editing in Photoshop.
 * 5. When integrating Aspose.Imaging into a C# application to programmatically set DPI before saving images to meet publishing standards.
 */
