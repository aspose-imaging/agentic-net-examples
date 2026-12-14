// HOW-TO: Convert ODG to PNG in C# with Proper Resource Disposal (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.odg";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to generate web‑ready PNG thumbnails from OpenDocument graphics (ODG) files in a C# application while ensuring memory is released promptly.
 * 2. When building a document conversion service that receives ODG uploads and returns PNG images, using Aspose.Imaging to handle the conversion safely inside a using block.
 * 3. When automating a batch job that processes a folder of ODG drawings into PNG assets for a mobile app, and you want deterministic disposal of image objects to avoid leaks.
 * 4. When integrating ODG to PNG conversion into a Windows service that runs continuously, proper resource disposal prevents the service from exhausting system resources.
 * 5. When creating a desktop tool that lets users preview ODG files as PNG previews, wrapping the Image.Load call in a using statement guarantees the file handle is closed after each preview.
 */
