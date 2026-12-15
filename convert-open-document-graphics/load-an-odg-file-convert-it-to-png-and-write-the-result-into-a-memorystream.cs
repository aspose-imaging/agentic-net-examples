// HOW-TO: Convert ODG File To PNG In Memory Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OdgToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input path
                string inputPath = "input.odg";

                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Load the ODG image
                using (Image image = Image.Load(inputPath))
                {
                    // Prepare a memory stream for the PNG output
                    using (MemoryStream outputStream = new MemoryStream())
                    {
                        // Save the image as PNG into the memory stream
                        image.Save(outputStream, new PngOptions());

                        // Optionally, reset the stream position for further reading
                        outputStream.Position = 0;

                        // At this point, outputStream contains the PNG data.
                        // For demonstration, you could write its length:
                        Console.WriteLine($"PNG data size: {outputStream.Length} bytes");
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
 * 1. When you need to generate a PNG preview of an ODG drawing without writing a temporary file to disk.
 * 2. When you are building a web API that receives ODG uploads and returns the image as a PNG stream.
 * 3. When you want to embed ODG graphics into a PDF or email by first converting them to PNG in memory.
 * 4. When you are processing a batch of ODG files in a background service and need the PNG data for further analysis.
 * 5. When you need to display ODG content in a Windows Forms or WPF application that only supports PNG images.
 */
