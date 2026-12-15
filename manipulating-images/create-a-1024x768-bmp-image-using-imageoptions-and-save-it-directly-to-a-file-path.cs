// HOW-TO: Create a 1024x768 BMP Image and Save to File in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output\\output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };
            using (RasterImage canvas = (RasterImage)Image.Create(options, 1024, 768))
            {
                canvas.Save();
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
 * 1. When you need to generate a blank BMP canvas of a specific resolution for further drawing or watermarking in a .NET application.
 * 2. When you want to programmatically create a thumbnail or placeholder image in BMP format for legacy systems that only accept BMP files.
 * 3. When you are building a batch process that creates empty images to reserve space in a file system before populating them with pixel data.
 * 4. When you need to export a report or chart as a BMP file with a fixed size without using external image editors.
 * 5. When you are testing image processing pipelines and require a known-size BMP file to verify loading, resizing, or conversion logic.
 */
