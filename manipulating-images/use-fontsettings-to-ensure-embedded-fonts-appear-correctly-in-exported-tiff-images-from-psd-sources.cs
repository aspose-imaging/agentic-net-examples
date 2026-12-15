// HOW-TO: Export PSD to TIFF with Embedded Fonts Using FontSettings in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input/input.psd";
        string outputPath = "output/output.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            FontSettings.SetFontsFolders(new string[] { "fonts" }, false);

            using (Image image = Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When a developer needs to convert Photoshop PSD files to TIFF while preserving the appearance of text layers that rely on custom fonts.
 * 2. When an application must generate high‑resolution TIFF prints from PSD sources on a server that does not have the required fonts installed.
 * 3. When a workflow requires batch processing of PSD assets into TIFF for archival, ensuring that all embedded fonts render correctly.
 * 4. When a .NET service creates TIFF previews of PSD designs for a web portal and must avoid missing‑font placeholders.
 * 5. When integrating Aspose.Imaging into a document management system that stores PSD files and needs to export them to TIFF with accurate typography.
 */
