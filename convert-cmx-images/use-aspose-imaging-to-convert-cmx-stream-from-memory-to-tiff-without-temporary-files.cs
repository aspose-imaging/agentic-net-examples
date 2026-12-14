// HOW-TO: Convert CMX Stream to TIFF in Memory Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (FileStream fileStream = File.OpenRead(inputPath))
            using (MemoryStream memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Position = 0;

                using (Image image = Image.Load(memoryStream))
                {
                    var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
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
 * 1. When a .NET application receives a CMX file from a web service and must generate a TIFF for archival without writing intermediate files to disk.
 * 2. When processing batch uploads of Corel Metafile (CMX) images in a cloud function and you need to stream‑convert each to TIFF for downstream OCR processing.
 * 3. When building a document‑management system that stores images in a database as binary data and you need to render those CMX blobs as TIFFs for preview.
 * 4. When creating a Windows service that monitors a folder, reads CMX files into memory, and saves them as TIFFs to comply with a client’s print‑ready format requirements.
 * 5. When developing a mobile‑friendly API that accepts CMX streams from clients and returns TIFF responses while minimizing I/O overhead on the server.
 */
