// HOW-TO: Crop Margins From ODG Image And Save As PNG In C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.odg";
        string outputPath = "output\\cropped.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                // Define crop margins (left, right, top, bottom)
                int left = 10;
                int right = 10;
                int top = 10;
                int bottom = 10;

                raster.Crop(left, right, top, bottom);

                PngOptions pngOptions = new PngOptions();
                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to extract a specific area from an OpenDocument Graphic (ODG) file and deliver it as a PNG for web thumbnails.
 * 2. When you must remove unwanted borders from a scanned ODG diagram before embedding it in a PDF report.
 * 3. When an application processes user‑uploaded ODG drawings and must provide a cropped PNG preview for a UI gallery.
 * 4. When automating batch conversion of ODG assets, cropping consistent margins to match a design system’s layout guidelines.
 * 5. When integrating legacy ODG graphics into a C# desktop app that requires PNG images with precise cropping for accurate rendering.
 */
