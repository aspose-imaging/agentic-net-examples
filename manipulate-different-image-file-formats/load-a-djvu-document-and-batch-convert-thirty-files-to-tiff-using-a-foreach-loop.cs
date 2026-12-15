// HOW-TO: Batch Convert Up To 30 DjVu Files To TIFF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.djvu");

            foreach (var inputPath in files.Take(30))
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".tiff");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (DjvuImage image = (DjvuImage)Image.Load(inputPath))
                {
                    var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    tiffOptions.MultiPageOptions = new DjvuMultiPageOptions();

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
 * 1. When you need to automate conversion of a large set of scanned DjVu documents into multi‑page TIFF files for archival or OCR processing.
 * 2. When a document management system receives DjVu uploads and must store them as TIFF images compatible with Windows printers.
 * 3. When a batch job must process the first thirty DjVu files in a folder and generate TIFF versions for downstream image analysis.
 * 4. When you want to integrate Aspose.Imaging into a C# service that converts DjVu e‑books into TIFF for e‑reader compatibility.
 * 5. When a migration script must create TIFF backups of DjVu assets while preserving page order using multi‑page options.
 */
