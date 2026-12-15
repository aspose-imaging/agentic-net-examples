// HOW-TO: Convert TIFF to PNG and Save to MemoryStream in C# (Aspose.Imaging for .NET)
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

namespace ImageConversionApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output paths
                string inputPath = "input.tif";
                string outputPath = "output.png";

                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load the source image
                using (Image image = Image.Load(inputPath))
                {
                    // Prepare PNG save options
                    var pngOptions = new PngOptions();

                    // Save to MemoryStream
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        image.Save(memoryStream, pngOptions);

                        // Optionally, write the PNG bytes to a file
                        File.WriteAllBytes(outputPath, memoryStream.ToArray());

                        // The MemoryStream can now be used for network transmission
                        // Example: reset position if needed
                        memoryStream.Position = 0;
                        // Transmission logic would go here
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
 * 1. When you need to send a converted PNG image over a web API without writing it to disk first.
 * 2. When an application must transform high‑resolution TIFF files into lightweight PNGs for email attachments.
 * 3. When a server processes uploaded TIFF scans and streams the PNG result directly to a client browser.
 * 4. When you want to store PNG data in a database BLOB after converting from TIFF in a C# service.
 * 5. When a microservice generates PNG thumbnails from TIFF sources and passes them through a message queue.
 */
