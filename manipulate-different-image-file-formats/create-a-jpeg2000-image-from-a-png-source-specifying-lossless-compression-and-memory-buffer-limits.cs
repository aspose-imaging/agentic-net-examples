// HOW-TO: Convert PNG to JPEG2000 with Lossless Compression and Buffer Size Hint in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\source.png";
        string outputPath = "Output\\result.jp2";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath, new Aspose.Imaging.LoadOptions() { BufferSizeHint = 10 }))
            {
                var options = new Jpeg2000Options();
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
 * 1. When you need to archive high‑resolution PNG graphics as lossless JPEG2000 files while controlling memory usage in a .NET application.
 * 2. When a server‑side image processing service must convert user‑uploaded PNGs to JPEG2000 for efficient storage without quality loss.
 * 3. When building a medical‑imaging workflow that requires lossless conversion from PNG scans to JPEG2000 while limiting buffer allocation.
 * 4. When generating print‑ready assets where PNG sources are transformed to JPEG2000 to meet publishing standards and keep memory footprint low.
 * 5. When creating a batch conversion tool that processes large PNG batches into JPEG2000 on limited‑resource machines using Aspose.Imaging.
 */
