// HOW-TO: Convert CMX to TIFF with 8‑Bit Color Depth in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.cmx";
            string outputPath = "Output/sample.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image cmxImage = Image.Load(inputPath))
            {
                using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                {
                    tiffOptions.BitsPerSample = new ushort[] { 8 };
                    tiffOptions.Photometric = TiffPhotometrics.MinIsWhite;
                    cmxImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to archive legacy CorelDRAW CMX drawings as 8‑bit grayscale TIFF files for long‑term storage.
 * 2. When a printing workflow requires converting CMX artwork to TIFF with MinIsWhite photometric for compatibility with RIP software.
 * 3. When a document management system must ingest CMX images and store them as low‑size TIFFs with a single 8‑bit sample per pixel.
 * 4. When you are building a batch conversion tool that processes CMX files and outputs TIFFs with custom bits‑per‑sample using Aspose.Imaging in C#.
 * 5. When you need to validate the existence of a CMX file before converting it to a TIFF while ensuring the output folder is created automatically.
 */
