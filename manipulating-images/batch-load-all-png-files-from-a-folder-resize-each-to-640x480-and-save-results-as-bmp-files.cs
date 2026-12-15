// HOW-TO: Batch Convert PNG Images to BMP with Resize to 640x480 in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output folders
            string inputFolder = @"C:\InputImages";
            string outputFolder = @"C:\OutputImages";

            // Ensure output folder exists
            Directory.CreateDirectory(outputFolder);

            // Get all PNG files in the input folder
            string[] pngFiles = Directory.GetFiles(inputFolder, "*.png");

            foreach (string inputPath in pngFiles)
            {
                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Prepare output path with .bmp extension
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".bmp");

                // Ensure the directory for the output file exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load the PNG image
                using (Image image = Image.Load(inputPath))
                {
                    // Convert to RasterImage if possible
                    if (image is RasterImage rasterImage)
                    {
                        // Resize to 640x480 using Lanczos resample
                        rasterImage.Resize(640, 480, ResizeType.LanczosResample);

                        // Save as BMP
                        rasterImage.Save(outputPath);
                    }
                    else
                    {
                        Console.Error.WriteLine($"Unsupported image type: {inputPath}");
                    }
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
 * 1. When you need to process a folder of PNG screenshots and generate BMP files sized for a legacy Windows application.
 * 2. When you want to automate resizing of product photos to a standard 640x480 resolution before converting them to BMP for printing.
 * 3. When a game engine only accepts BMP textures, and you must batch‑convert PNG assets while ensuring they fit a specific screen size.
 * 4. When preparing images for a medical imaging system that requires BMP format at a fixed resolution, and you need to handle many files at once.
 * 5. When migrating a website’s icons from PNG to BMP for compatibility with an older browser, and you must uniformly resize them to 640x480.
 */
