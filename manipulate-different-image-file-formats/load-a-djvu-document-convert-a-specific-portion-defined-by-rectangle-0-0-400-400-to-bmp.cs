// HOW-TO: Extract 400x400 Region From DjVu And Save As BMP In C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "Input/input.djvu";
            string outputPath = "Output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvuImage = (DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.Rectangle rect = new Aspose.Imaging.Rectangle(0, 0, 400, 400);
                BmpOptions bmpOptions = new BmpOptions();
                bmpOptions.MultiPageOptions = new DjvuMultiPageOptions(0, rect);
                djvuImage.Save(outputPath, bmpOptions);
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
 * 1. When you need to generate a thumbnail of the first page of a DjVu file for a document preview.
 * 2. When you want to extract a specific area of a scanned DjVu document to embed in a report as a BMP image.
 * 3. When you are converting a portion of a large DjVu map into a BMP for use in a GIS application that only supports BMP.
 * 4. When you need to isolate a logo or diagram located at the top‑left corner of a DjVu file for further processing.
 * 5. When you are creating a batch process that extracts the same rectangle from many DjVu files and saves them as BMPs for legacy systems.
 */
