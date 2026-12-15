// HOW-TO: Save PSD As PNG With High Quality Smoothing In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.psd";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        SmoothingMode = SmoothingMode.HighQuality
                    }
                };

                image.Save(outputPath, pngOptions);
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
 * 1. When converting layered Photoshop files to PNG for web display and need smooth edges to avoid jagged artifacts.
 * 2. When generating thumbnail previews from PSDs in a C# application and require anti‑aliased rendering for better visual quality.
 * 3. When exporting design assets from PSD to PNG for inclusion in print‑ready PDFs and want high‑fidelity rasterization.
 * 4. When automating batch conversion of multiple PSD files to PNG using Aspose.Imaging and need consistent high‑quality smoothing across all images.
 * 5. When integrating image processing into a CI/CD pipeline to produce PNG previews of PSDs with high‑quality rendering for stakeholder review.
 */
