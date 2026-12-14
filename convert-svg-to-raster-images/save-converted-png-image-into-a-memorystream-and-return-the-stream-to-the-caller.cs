// HOW-TO: Convert TIFF to PNG and Return MemoryStream in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
            try
            {
                string inputPath = "input.tif";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                MemoryStream pngStream = ConvertTiffToPngStream(inputPath);

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Save the stream to the output file
                File.WriteAllBytes(outputPath, pngStream.ToArray());

                // Optionally, you can use the stream further here
                // For example, write its length
                Console.WriteLine($"PNG stream length: {pngStream.Length} bytes");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }

        static MemoryStream ConvertTiffToPngStream(string inputPath)
        {
            // Load the TIFF image
            using (Image image = Image.Load(inputPath))
            {
                // Prepare a memory stream to hold the PNG data
                MemoryStream pngStream = new MemoryStream();

                // Save the image as PNG into the memory stream
                PngOptions pngOptions = new PngOptions();
                image.Save(pngStream, pngOptions);

                // Reset stream position to the beginning for further reading
                pngStream.Position = 0;

                return pngStream;
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert uploaded TIFF files to PNG on a server and send the image back without writing a temporary file.
 * 2. When building a web API that returns image data as a stream for client‑side rendering or further processing.
 * 3. When processing large batches of TIFF documents in memory to avoid disk I/O overhead in a C# background service.
 * 4. When integrating Aspose.Imaging into a Windows service that generates PNG thumbnails from TIFF scans and stores them in a database as byte arrays.
 * 5. When creating a PDF or email attachment where the image must be supplied as a MemoryStream rather than a physical file.
 */
