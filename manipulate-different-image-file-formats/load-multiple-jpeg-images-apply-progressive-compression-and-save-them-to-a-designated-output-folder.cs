// HOW-TO: Batch Convert JPEGs to Progressive Compression in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            string[] inputFiles = Directory.GetFiles(inputFolder, "*.jpg");

            foreach (string inputPath in inputFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (JpegImage image = (JpegImage)Image.Load(inputPath))
                {
                    JpegOptions options = new JpegOptions
                    {
                        CompressionType = JpegCompressionMode.Progressive
                    };

                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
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
 * 1. When you need to reduce the file size of many JPEG photos for faster web page loading while keeping visual quality by saving them as progressive JPEGs.
 * 2. When you are preparing an online product catalog and want all product images saved in progressive JPEG format to improve perceived loading speed for customers.
 * 3. When you must automate the migration of legacy JPEG assets to a progressive encoding as part of a content management system upgrade.
 * 4. When you want to batch process user‑uploaded pictures on a server, applying progressive compression before storing them in a cloud storage bucket.
 * 5. When you are building a desktop utility that organizes images into an output folder and ensures each JPEG is saved with progressive encoding for better compatibility with modern browsers.
 */
