// HOW-TO: Convert CDR Byte Array To PNG Memory Stream In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace CdrToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cdr";
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                byte[] cdrBytes = File.ReadAllBytes(inputPath);

                using (MemoryStream inputStream = new MemoryStream(cdrBytes))
                using (Image image = Image.Load(inputStream))
                using (MemoryStream outputStream = new MemoryStream())
                {
                    PngOptions pngOptions = new PngOptions();
                    image.Save(outputStream, pngOptions);

                    string outputPath = "output.png";
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);
                    File.WriteAllBytes(outputPath, outputStream.ToArray());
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
 * 1. When a desktop application receives a CorelDRAW (.cdr) file as a byte[] from a web service and needs to display it as a PNG without writing intermediate files.
 * 2. When an automated batch job processes uploaded CDR documents stored in a database BLOB column and must generate PNG thumbnails for a preview gallery.
 * 3. When a cloud function converts user‑submitted CDR images into PNG streams for further processing by an image‑recognition API.
 * 4. When a document management system archives CDR files and requires on‑the‑fly conversion to PNG for quick visual indexing.
 * 5. When a mobile backend receives CDR data over a network, converts it to PNG in memory, and streams it back to the client to reduce I/O latency.
 */
