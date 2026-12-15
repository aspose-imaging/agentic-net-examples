// HOW-TO: Convert JPEG to PNG and Save to Disk Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.jpg";
            string outputPath = "Output/result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    var pngOptions = new PngOptions();
                    image.Save(outStream, pngOptions);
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
 * 1. When a web application needs to convert uploaded JPEG photos to PNG format before storing them on the server.
 * 2. When a batch processing tool must generate lossless PNG copies of existing JPEG images for archival purposes.
 * 3. When an e‑commerce platform wants to provide product images in PNG to support transparent backgrounds while keeping the original JPEG files.
 * 4. When a desktop utility automates the conversion of user‑selected JPEG files to PNG for compatibility with graphics software that only reads PNG.
 * 5. When a reporting service creates PNG charts from JPEG sources to embed them in PDF documents that require a raster format with no compression artifacts.
 */
