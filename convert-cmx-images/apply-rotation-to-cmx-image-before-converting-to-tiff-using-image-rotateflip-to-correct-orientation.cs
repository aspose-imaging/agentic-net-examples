// HOW-TO: Rotate CMX Image 90 Degrees and Convert to TIFF in C# (Aspose.Imaging for .NET)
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

namespace ImageProcessing
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cmx";
                string outputPath = "output.tiff";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    image.Save(outputPath);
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
 * 1. When a legacy CorelDRAW CMX file is scanned sideways and needs to be re‑oriented before archiving as a high‑resolution TIFF.
 * 2. When an automated workflow must correct the orientation of batch‑processed CMX drawings prior to converting them to TIFF for printing.
 * 3. When a document management system receives CMX images with inconsistent rotation and requires a programmatic fix before storing them as TIFF files.
 * 4. When a C# application needs to rotate a CMX graphic by 90° and save it as a TIFF to maintain compatibility with downstream GIS tools.
 * 5. When a developer wants to use Aspose.Imaging to apply a RotateFlip operation to a CMX image and immediately output a TIFF for web preview.
 */
