// HOW-TO: Save PNG As BMP To MemoryStream Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image image = Image.Load(inputPath))
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    BmpOptions bmpOptions = new BmpOptions();
                    image.Save(memoryStream, bmpOptions);

                    // The BMP image is now in memoryStream for further processing.
                    // Example: reset position to beginning if needed.
                    memoryStream.Position = 0;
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
 * 1. When you need to convert a user‑uploaded PNG into BMP for a legacy system that only accepts BMP data stored in a MemoryStream.
 * 2. When you want to create a BMP thumbnail from an image without writing temporary files to disk, keeping the result in memory for further processing.
 * 3. When you are building a web API that must return BMP bytes directly in the response, avoiding the overhead of saving intermediate files.
 * 4. When you have to pass a BMP image to another library or service that requires a Stream input, such as a PDF generator or printer driver.
 * 5. When you are running batch image transformations in a background service and want to keep intermediate BMP data in memory to improve performance and reduce I/O.
 */
