// HOW-TO: Extract a Rectangle from DjVu and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.djvu";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Aspose.Imaging.FileFormats.Djvu.DjvuImage djvuImage = (Aspose.Imaging.FileFormats.Djvu.DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                var rect = new Aspose.Imaging.Rectangle(50, 50, 300, 300);
                pngOptions.MultiPageOptions = new DjvuMultiPageOptions(0, rect);
                djvuImage.Save(outputPath, pngOptions);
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
 * 1. When you need to display only a specific region of a scanned DjVu page on a web page, you can extract that area and convert it to a lightweight PNG.
 * 2. When generating thumbnails for a document viewer, extracting a defined rectangle from the first DjVu page and saving it as PNG provides a fast preview.
 * 3. When processing legal documents stored as DjVu, you may need to isolate a signature block by cropping a rectangle and exporting it to PNG for verification.
 * 4. When creating assets for a mobile app, you can pull a particular diagram section from a DjVu file and convert it to PNG to reduce file size and improve compatibility.
 * 5. When automating archival workflows, extracting a region of interest from a DjVu file and saving it as PNG enables downstream OCR or image analysis tools to work with a standard format.
 */
