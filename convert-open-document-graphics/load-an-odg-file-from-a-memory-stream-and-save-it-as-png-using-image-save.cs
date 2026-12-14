// HOW-TO: Convert ODG File To PNG From Memory Stream In C# (Aspose.Imaging for .NET)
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
            const string inputPath = "input.odg";
            const string outputPath = "output\\output.png";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                byte[] fileBytes = File.ReadAllBytes(inputPath);
                using var memoryStream = new MemoryStream(fileBytes);
                using var image = Image.Load(memoryStream);

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to display an OpenDocument graphics (ODG) diagram on a web page that only supports PNG images.
 * 2. When you are processing uploaded ODG files in a web API and must convert them to PNG for thumbnail generation without writing the original file to disk.
 * 3. When you have ODG content stored in a database as a byte array and want to render it as a PNG for reporting or printing.
 * 4. When you are building a batch conversion tool that reads ODG files into memory and saves them as PNG to reduce file size and improve compatibility with third‑party tools.
 * 5. When you need to programmatically convert ODG drawings to PNG inside a Windows service that works with streams for better memory management.
 */
