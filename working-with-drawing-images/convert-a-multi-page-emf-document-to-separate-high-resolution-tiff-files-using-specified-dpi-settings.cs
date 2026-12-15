// HOW-TO: Convert Multi-Page EMF To High-Resolution TIFF Files In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            string outputDirectory = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.tif");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                        tiffOptions.ResolutionSettings = new ResolutionSetting(300, 300);
                        tiffOptions.MultiPageOptions = new MultiPageOptions(new IntRange(i, 1));

                        image.Save(outputPath, tiffOptions);
                    }
                }
                else
                {
                    string outputPath = Path.Combine(outputDirectory, "output.tif");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    tiffOptions.ResolutionSettings = new ResolutionSetting(300, 300);

                    image.Save(outputPath, tiffOptions);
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
 * 1. When you need to split a multi‑page vector EMF report into individual high‑resolution TIFF images for printing or archival.
 * 2. When a document‑management system requires each page of an EMF diagram to be saved as a 300 dpi TIFF for compatibility with legacy scanners.
 * 3. When generating raster previews of each EMF page at a specific DPI for a web gallery or e‑learning platform.
 * 4. When converting EMF drawings exported from CAD software into separate TIFF files to meet regulatory submission standards that demand raster images.
 * 5. When automating batch processing of EMF files to create page‑by‑page TIFFs with consistent resolution for OCR or image‑analysis pipelines.
 */
