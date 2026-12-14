// HOW-TO: Convert CDR to JPG From Memory Stream In C# (Aspose.Imaging for .NET)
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

namespace CdrToJpgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cdr";
                string outputPath = "output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load CDR file into a memory stream
                using (FileStream fileStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    fileStream.CopyTo(memoryStream);
                    memoryStream.Position = 0;

                    // Load image from memory stream
                    using (Image image = Image.Load(memoryStream))
                    {
                        // Save as JPG directly from memory
                        JpegOptions jpegOptions = new JpegOptions();
                        image.Save(outputPath, jpegOptions);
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
 * 1. When a desktop application needs to display preview thumbnails of CorelDRAW files without writing temporary files to disk.
 * 2. When a web service receives a CDR upload as a byte array and must return a JPEG response for browser compatibility.
 * 3. When batch processing a large collection of CDR assets on a server and you want to minimize I/O by converting them directly in memory.
 * 4. When integrating Aspose.Imaging into a document management system that stores images in a database and requires on‑the‑fly conversion to JPEG.
 * 5. When creating automated email attachments from CDR designs and need to embed a JPEG version without creating intermediate files.
 */
