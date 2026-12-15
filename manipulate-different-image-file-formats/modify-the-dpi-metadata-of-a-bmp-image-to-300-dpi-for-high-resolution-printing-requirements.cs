// HOW-TO: Set BMP Image DPI to 300 for High Resolution Printing in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output\\output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (BmpImage image = (BmpImage)Image.Load(inputPath))
            {
                image.HorizontalResolution = 300;
                image.VerticalResolution = 300;
                image.Save(outputPath);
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
 * 1. When preparing BMP graphics for a brochure that will be printed on a high‑resolution printer, you need to set the image DPI to 300 to ensure crisp output.
 * 2. When converting legacy BMP files to meet print‑ready specifications, adjusting the horizontal and vertical resolution programmatically avoids manual editing.
 * 3. When automating a batch process that generates BMP assets for a catalog, you must enforce a 300 DPI setting so all pages have consistent quality.
 * 4. When integrating image handling into a C# application that supplies artwork to a publishing workflow, updating the DPI metadata ensures the files comply with the publisher’s guidelines.
 * 5. When fixing DPI metadata of scanned BMP images before sending them to a print shop, setting both resolutions to 300 DPI prevents scaling issues.
 */
