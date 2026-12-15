// HOW-TO: Batch Resize Images to 400 Pixels Width and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.ResizeWidthProportionally(400);
                    using (PngOptions options = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    })
                    {
                        image.Save(outputPath, options);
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
 * 1. When you need to generate web‑ready thumbnails from a folder of mixed‑format photos by scaling each image to a uniform 400‑pixel width while keeping the original aspect ratio and outputting PNG files.
 * 2. When an e‑commerce platform requires all product images to be resized to a consistent width for faster page loads, and the images must be stored as lossless PNGs for quality preservation.
 * 3. When a desktop application must process a batch of user‑uploaded pictures, automatically adjusting their width to 400 pixels and converting them to PNG before saving them to a server directory.
 * 4. When a content management system needs to standardize legacy image assets of various formats (JPEG, BMP, GIF) to a fixed width for responsive design, using C# and Aspose.Imaging to preserve proportions.
 * 5. When a marketing automation script has to prepare a set of banner images for email campaigns, resizing each to 400 pixels wide and converting to PNG to ensure consistent rendering across email clients.
 */
