// HOW-TO: Change TGA Image DPI From 72 To 300 And Save As TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/input.tga";
        string outputPath = "Output/converted.tiff";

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
                using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                {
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
 * 1. When preparing game assets that need print‑ready quality, a developer can raise a TGA file’s DPI to 300 and convert it to a lossless TIFF for high‑resolution printing.
 * 2. When integrating legacy TGA textures into a desktop‑publishing workflow, the code updates the image resolution and saves it as a TIFF compatible with publishing software.
 * 3. When a client requires a specific DPI for regulatory documentation, a developer can programmatically adjust the DPI of the source TGA and export it as a TIFF without manual editing.
 * 4. When automating batch conversion of low‑resolution TGA screenshots to archival‑grade TIFF files, this snippet ensures each image is saved with a 300 DPI setting.
 * 5. When building a .NET service that receives TGA images from a scanner and must deliver them as 300‑DPI TIFFs for downstream image‑analysis tools, the code performs the required transformation.
 */
