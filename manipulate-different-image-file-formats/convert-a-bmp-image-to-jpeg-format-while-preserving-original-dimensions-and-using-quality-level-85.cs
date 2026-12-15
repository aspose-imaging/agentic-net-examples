// HOW-TO: Convert BMP image to JPEG with quality 85 in C# (Aspose.Imaging for .NET)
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

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            const string inputPath = "input.bmp";
            const string outputPath = "output.jpg";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions
                    {
                        Quality = 85
                    };
                    image.Save(outputPath, jpegOptions);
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
 * 1. When you need to reduce the file size of a BMP screenshot for web upload while keeping its original dimensions, you can convert it to a JPEG with a quality level of 85 using Aspose.Imaging in C#.
 * 2. When a legacy desktop application stores scanned documents as BMP files and you must deliver them as JPEGs to a cloud service that only accepts JPEG, this code performs the conversion with controlled compression.
 * 3. When generating thumbnails for a photo gallery, you may want to read a high‑resolution BMP and save it as a JPEG at quality 85 to balance visual fidelity and bandwidth.
 * 4. When automating a batch job that processes user‑uploaded BMP avatars, you can use this snippet to convert each image to JPEG with consistent quality before saving them to the database.
 * 5. When integrating with a third‑party API that requires JPEG input, you can load a BMP asset, preserve its dimensions, and export it as a JPEG at quality 85 directly from C# code.
 */
