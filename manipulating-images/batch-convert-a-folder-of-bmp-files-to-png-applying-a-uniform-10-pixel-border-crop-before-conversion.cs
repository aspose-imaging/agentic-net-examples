// HOW-TO: Batch Convert BMP Folder to PNG with 10-Pixel Crop in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = @"C:\Images\Input";
            string outputFolder = @"C:\Images\Output";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputFolder);

            foreach (string inputPath in Directory.GetFiles(inputFolder, "*.bmp"))
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".png");

                // Ensure the directory for the output file exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = image as RasterImage;
                    if (raster == null)
                    {
                        Console.Error.WriteLine($"Unable to process image: {inputPath}");
                        continue;
                    }

                    int newWidth = raster.Width - 20;
                    int newHeight = raster.Height - 20;

                    if (newWidth <= 0 || newHeight <= 0)
                    {
                        Console.Error.WriteLine($"Image too small to crop: {inputPath}");
                        continue;
                    }

                    Rectangle cropRect = new Rectangle(10, 10, newWidth, newHeight);
                    raster.Crop(cropRect);
                    raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to prepare a large set of legacy BMP screenshots for a web gallery by converting them to PNG and removing a uniform border.
 * 2. When an automated build process must generate optimized PNG assets from BMP design files while trimming a 10‑pixel margin.
 * 3. When a desktop application imports user‑provided BMP images and must store them as cropped PNGs for consistent display.
 * 4. When migrating a legacy document archive that stores scanned BMP pages, and you want to batch‑convert them to PNG with a small border removed.
 * 5. When creating thumbnails for a photo‑management system that requires BMP sources to be cropped and saved as PNG for faster loading.
 */
