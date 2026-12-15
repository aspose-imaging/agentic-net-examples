// HOW-TO: Create BMP Thumbnails with Thin Black Border in C# Batch (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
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
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.bmp");
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + "_thumb.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    // Resize to thumbnail (e.g., 100x100)
                    image.Resize(100, 100);

                    // Draw thin border
                    Graphics graphics = new Graphics(image);
                    Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 1);
                    graphics.DrawRectangle(pen, 0, 0, image.Width - 1, image.Height - 1);

                    // Save thumbnail as BMP
                    BmpOptions options = new BmpOptions();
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
 * 1. When you need to generate small preview images for a large collection of BMP files and add a uniform border for visual consistency.
 * 2. When an application must automatically create 100x100 pixel thumbnails of scanned documents stored as BMP and highlight their edges for UI display.
 * 3. When a batch job processes user‑uploaded BMP graphics, resizes them, and draws a thin black rectangle to indicate selection or focus in a gallery.
 * 4. When you want to prepare BMP assets for a legacy system that requires fixed‑size images with a visible frame, using C# and Aspose.Imaging.
 * 5. When a Windows service has to read BMP files from a folder, produce bordered thumbnails, and save them to an output directory for further processing.
 */
