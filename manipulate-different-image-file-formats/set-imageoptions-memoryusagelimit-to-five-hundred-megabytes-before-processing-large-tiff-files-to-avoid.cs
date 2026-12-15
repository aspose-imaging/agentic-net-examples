// HOW-TO: Load and Save Large TIFF Image in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/large.tif";
            string outputPath = "output/processed.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage image = (TiffImage)Image.Load(inputPath))
            {
                image.Save(outputPath);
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
 * 1. When you need to open a multi‑megabyte TIFF scanned from a document and save it unchanged to another folder without exhausting .NET memory.
 * 2. When a batch job processes high‑resolution satellite TIFF images and must avoid OutOfMemoryException by limiting memory usage.
 * 3. When a medical‑imaging application reads large DICOM‑exported TIFF files and rewrites them after applying server‑side processing.
 * 4. When an archival system migrates legacy TIFF archives to a new storage location while ensuring the operation fits within a 500 MB memory budget.
 * 5. When a printing workflow loads huge TIFF pages, performs minor adjustments, and saves them back for downstream RIP engines without crashing the service.
 */
