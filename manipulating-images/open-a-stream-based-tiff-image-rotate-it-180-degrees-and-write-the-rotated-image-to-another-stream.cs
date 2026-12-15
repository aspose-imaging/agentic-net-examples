// HOW-TO: Rotate a TIFF Image 180 Degrees Using Streams in C# (Aspose.Imaging for .NET)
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

namespace ImageRotateApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.tif";
                string outputPath = "output.tif";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

                using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                using (Image image = Image.Load(inputStream))
                {
                    image.RotateFlip(RotateFlipType.Rotate180FlipNone);

                    using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        image.Save(outputStream);
                    }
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
 * 1. When you need to programmatically flip scanned TIFF documents 180 degrees before archiving them to ensure correct orientation.
 * 2. When a web service receives a TIFF image via a stream and must rotate it for downstream processing without loading the whole file into memory.
 * 3. When generating printable PDFs from multi‑page TIFF files and each page must be rotated 180 degrees to match printer requirements.
 * 4. When correcting upside‑down camera‑captured TIFF images on a server by rotating them while streaming directly to disk.
 * 5. When batch‑processing large TIFF files and you want to rotate each image using streams to minimize memory consumption.
 */
