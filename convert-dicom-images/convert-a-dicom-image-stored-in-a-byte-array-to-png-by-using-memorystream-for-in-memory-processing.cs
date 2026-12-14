// HOW-TO: Convert DICOM Byte Array to PNG In-Memory Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;

namespace DicomToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.dcm";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                byte[] inputBytes = File.ReadAllBytes(inputPath);
                using (var inputStream = new MemoryStream(inputBytes))
                {
                    using (var dicomImage = (DicomImage)Image.Load(inputStream))
                    {
                        var pngOptions = new PngOptions();

                        using (var outputStream = new MemoryStream())
                        {
                            dicomImage.Save(outputStream, pngOptions);
                            byte[] pngBytes = outputStream.ToArray();
                            File.WriteAllBytes(outputPath, pngBytes);
                        }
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
 * 1. When a medical imaging application receives DICOM data as a byte array and needs to display or store it as a PNG without writing temporary files.
 * 2. When a PACS integration service must convert incoming DICOM scans to PNG for thumbnail generation in a web portal.
 * 3. When a background job processes uploaded DICOM files and saves lightweight PNG versions for fast client‑side rendering.
 * 4. When a cloud function transforms DICOM streams into PNG to embed them in reports or emails.
 * 5. When a desktop utility reads DICOM files from memory, converts them to PNG, and writes the result to a user‑specified folder.
 */
