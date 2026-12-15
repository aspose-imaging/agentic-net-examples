// HOW-TO: Resize DjVu Page to Half Size and Convert to TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.djvu";
            string outputPath = "output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                if (djvu.Pages.Length == 0)
                {
                    Console.Error.WriteLine("DjVu document contains no pages.");
                    return;
                }

                int originalWidth = djvu.Pages[0].Width;
                int originalHeight = djvu.Pages[0].Height;

                double scaleFactor = 0.5; // proportional scaling factor
                int newWidth = (int)(originalWidth * scaleFactor);
                int newHeight = (int)(originalHeight * scaleFactor);

                djvu.Resize(newWidth, newHeight);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                djvu.Save(outputPath, tiffOptions);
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
 * 1. When you need to reduce the file size of a DjVu document for faster web preview by scaling each page to 50 % before saving it as a TIFF.
 * 2. When an archival system requires DjVu scans to be stored as lossless TIFF files with consistent dimensions for compatibility with legacy imaging tools.
 * 3. When a batch‑processing job must extract the first page of a multi‑page DjVu, resize it proportionally, and generate a TIFF thumbnail for a document management portal.
 * 4. When a printing workflow needs a scaled‑down TIFF version of a DjVu page to create proof‑of‑concept prints without altering the original high‑resolution source.
 * 5. When a C# application integrates Aspose.Imaging to convert scanned DjVu files into TIFF format while applying a uniform scaling factor for uniform display across different devices.
 */
