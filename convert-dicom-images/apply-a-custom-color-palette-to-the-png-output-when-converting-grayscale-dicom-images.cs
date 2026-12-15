// HOW-TO: Apply Custom Red Palette to PNG When Converting Grayscale DICOM in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string inputPath = Path.Combine(inputDirectory, "sample.dcm");
            string outputPath = Path.Combine(outputDirectory, "sample.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                dicom.Grayscale();

                Color[] paletteColors = new Color[256];
                for (int i = 0; i < 256; i++)
                {
                    paletteColors[i] = Color.FromArgb(255, i, 0, 0);
                }
                ColorPalette palette = new ColorPalette(paletteColors);

                PngOptions options = new PngOptions
                {
                    ColorType = PngColorType.IndexedColor,
                    Palette = palette,
                    Source = new FileCreateSource(outputPath, false)
                };

                dicom.Save(outputPath, options);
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
 * 1. When a medical imaging application needs to display grayscale DICOM scans with a red‑tone heat‑map in a web‑friendly PNG format.
 * 2. When converting DICOM files to PNG for archival while preserving a specific indexed color palette for consistent visual analysis.
 * 3. When generating diagnostic reports that require DICOM images rendered with a custom color scheme to highlight intensity variations.
 * 4. When building a PACS viewer that transforms grayscale DICOM slices into PNGs with a predefined palette for faster client‑side rendering.
 * 5. When automating batch processing of DICOM studies to produce PNG thumbnails using a custom palette for branding or visual consistency.
 */
