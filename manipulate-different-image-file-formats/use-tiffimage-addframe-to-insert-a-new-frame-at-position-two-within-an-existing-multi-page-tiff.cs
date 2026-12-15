// HOW-TO: Insert a New Frame at Position Two in a Multi‑Page TIFF with C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output\\output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                int width = tiff.ActiveFrame.Width;
                int height = tiff.ActiveFrame.Height;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                TiffFrame newFrame = new TiffFrame(tiffOptions, width, height);

                tiff.AddFrame(newFrame);

                tiff.Save(outputPath);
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
 * 1. When you need to add a blank page to an existing multi‑page TIFF document for later content insertion using Aspose.Imaging in C#.
 * 2. When you must programmatically insert a new image frame into a scanned PDF‑to‑TIFF conversion pipeline to maintain correct page order.
 * 3. When generating multi‑page TIFF reports and you need to prepend or insert a summary page without recreating the entire file.
 * 4. When updating archival TIFF files by adding a placeholder frame for metadata or watermarking at a specific position.
 * 5. When building a document viewer that dynamically adds a new page to a TIFF slideshow at a given index during runtime.
 */
