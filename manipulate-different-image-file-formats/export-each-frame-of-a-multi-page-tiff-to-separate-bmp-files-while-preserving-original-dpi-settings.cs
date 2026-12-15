// HOW-TO: Export Each TIFF Frame To Separate BMP Files With Original DPI In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/multipage.tif";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                int index = 0;
                foreach (TiffFrame frame in tiff.Frames)
                {
                    tiff.ActiveFrame = frame;

                    string outputPath = $"Output/frame_{index}.bmp";
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    BmpOptions bmpOptions = new BmpOptions();
                    bmpOptions.ResolutionSettings = new ResolutionSetting(tiff.HorizontalResolution, tiff.VerticalResolution);

                    tiff.Save(outputPath, bmpOptions);
                    index++;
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
 * 1. When you need to split a multi‑page scanned TIFF document into individual BMP images for legacy systems that only accept BMP format.
 * 2. When you must preserve the original DPI of each page while converting TIFF frames to BMP for accurate printing or measurement.
 * 3. When a batch process extracts each page of a medical imaging TIFF file to BMP for analysis by software that reads BMP metadata.
 * 4. When an archival workflow requires converting multi‑page TIFF archives into separate BMP files to store each page as a distinct high‑resolution image.
 * 5. When a .NET application needs to generate BMP thumbnails from each page of a TIFF for display in a gallery while keeping the original resolution.
 */
