// HOW-TO: Convert EMF to PNG with Custom DPI Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.emf";
            string outputPath = "Output\\sample.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    ResolutionSettings = new Aspose.Imaging.ResolutionSetting(300, 300)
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
 * 1. When you need to generate high‑resolution PNG files from vector EMF graphics for print‑ready PDFs.
 * 2. When a desktop application must export user‑drawn EMF diagrams to PNG thumbnails at 300 dpi for a gallery view.
 * 3. When an automated batch process converts legacy EMF icons to PNG assets while preserving a specific DPI for UI scaling.
 * 4. When a reporting service creates PNG charts from EMF templates and requires a fixed DPI to match corporate branding guidelines.
 * 5. When a migration tool replaces EMF files with PNG equivalents and needs to set the resolution to ensure consistent appearance on high‑density displays.
 */
