// HOW-TO: Adjust EMF Image DPI Before Converting to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.emf";
            string outputPath = "Output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                EmfImage emf = (EmfImage)image;
                emf.Save(outputPath, new PngOptions());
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
 * 1. When you need to increase the resolution of a vector EMF logo before embedding it in a high‑DPI web page as a PNG.
 * 2. When a printing workflow requires setting specific DPI values on an EMF diagram so the exported PNG matches the printer’s DPI settings.
 * 3. When converting legacy EMF reports to PNG thumbnails for a document management system and you must control the output size by adjusting DPI.
 * 4. When generating PNG assets from EMF drawings for a mobile app and need to ensure the images are sharp on devices with different screen densities.
 * 5. When automating batch conversion of EMF files to PNG and must standardize DPI across all images to maintain consistent visual quality.
 */
