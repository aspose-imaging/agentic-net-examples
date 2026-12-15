// HOW-TO: Convert OTG to BMP with 150 DPI Resolution in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.otg";
            string outputPath = "Output\\sample.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (BmpOptions options = new BmpOptions())
                {
                    options.ResolutionSettings = new ResolutionSetting(150, 150);
                    image.Save(outputPath, options);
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
 * 1. When a CAD system exports drawings as OTG files and a Windows application needs BMP images at 150 DPI for printing or display.
 * 2. When a batch processing tool must convert legacy OTG graphics to BMP format while enforcing a specific DPI for consistent layout in reports.
 * 3. When a web service receives OTG uploads and must generate BMP thumbnails with a fixed 150 DPI resolution for preview generation.
 * 4. When migrating archival engineering assets, developers can use this code to re‑encode OTG files to BMP with the required DPI for compatibility with older imaging software.
 * 5. When creating documentation that embeds BMP images, setting the resolution to 150 DPI ensures the images match the document’s layout specifications.
 */
