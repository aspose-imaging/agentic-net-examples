// HOW-TO: Get JPEG Image Width and Height in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                Console.WriteLine($"Width: {image.Width}, Height: {image.Height}");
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
 * 1. When building a photo gallery app that needs to display thumbnails, a developer can read the JPEG dimensions to calculate appropriate scaling ratios.
 * 2. When validating user‑uploaded images on a web server, the code helps ensure the file meets required width and height constraints before processing.
 * 3. When generating dynamic PDF reports that embed images, knowing the JPEG size allows precise placement and sizing of the picture on the page.
 * 4. When performing batch image analysis, a developer can log each JPEG’s dimensions to create an inventory of image resolutions for quality control.
 * 5. When creating a responsive UI layout, retrieving the image’s width and height enables the program to adjust container sizes programmatically.
 */
