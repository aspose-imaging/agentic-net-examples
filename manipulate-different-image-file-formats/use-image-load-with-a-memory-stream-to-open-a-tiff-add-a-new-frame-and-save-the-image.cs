// HOW-TO: Add a New Frame to a TIFF Image Using MemoryStream in C# (Aspose.Imaging for .NET)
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

            using (var ms = new MemoryStream(File.ReadAllBytes(inputPath)))
            {
                using (TiffImage tiff = (TiffImage)Image.Load(ms))
                {
                    TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                    TiffFrame newFrame = new TiffFrame(options, tiff.Width, tiff.Height);
                    tiff.AddFrame(newFrame);
                    tiff.Save(outputPath);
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
 * 1. When you need to programmatically append a blank page to an existing multi‑page TIFF stored in a byte array before sending it to a document management system.
 * 2. When a scanning application receives TIFF data over a network stream and must add an extra frame for a cover page before saving the file locally.
 * 3. When generating a multi‑page TIFF report where each page is created separately and you need to insert a new frame into the loaded image without writing to disk first.
 * 4. When converting in‑memory image data to a TIFF, then adding a watermark frame to the stack before exporting the final file.
 * 5. When a legacy system provides TIFF files as byte streams and you must augment them with an additional frame for compliance metadata before archiving.
 */
