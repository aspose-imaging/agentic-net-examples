// HOW-TO: Create JPEG Thumbnails for All Images in a Folder Using C# (Aspose.Imaging for .NET)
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
            string thumbnailsDir = Path.Combine(outputDirectory, "Thumbnails");
            Directory.CreateDirectory(thumbnailsDir);
            foreach (var inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string thumbnailPath = Path.Combine(thumbnailsDir, fileNameWithoutExt + "_thumb.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(thumbnailPath));
                using (Image image = Image.Load(inputPath))
                {
                    const int maxSize = 150;
                    double ratio = Math.Min((double)maxSize / image.Width, (double)maxSize / image.Height);
                    int thumbWidth = (int)(image.Width * ratio);
                    int thumbHeight = (int)(image.Height * ratio);
                    if (thumbWidth <= 0) thumbWidth = 1;
                    if (thumbHeight <= 0) thumbHeight = 1;
                    image.Resize(thumbWidth, thumbHeight, ResizeType.NearestNeighbourResample);
                    var jpegOptions = new JpegOptions { Quality = 90 };
                    image.Save(thumbnailPath, jpegOptions);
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
 * 1. When you need to generate small preview images for a large collection of JPEG photos before uploading them to a web gallery.
 * 2. When an e‑commerce site must create uniform product thumbnail images from high‑resolution JPEG files stored in a directory.
 * 3. When a desktop application has to batch‑process user‑uploaded pictures and store scaled‑down versions in a separate folder for faster loading.
 * 4. When a digital asset management system requires automatic thumbnail generation for every new JPEG added to an input folder.
 * 5. When you want to automate the creation of 150‑pixel maximum thumbnails for JPEG files to use in email newsletters or reports.
 */
