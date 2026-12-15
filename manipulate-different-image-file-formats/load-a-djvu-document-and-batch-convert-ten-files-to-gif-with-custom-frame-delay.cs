// HOW-TO: Batch Convert Up to Ten DjVu Files to GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory, "*.djvu");
            int count = Math.Min(10, files.Length);

            for (int i = 0; i < count; i++)
            {
                string inputPath = files[i];
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".gif");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
                {
                    GifOptions gifOptions = new GifOptions();
                    djvu.Save(outputPath, gifOptions);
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
 * 1. When you need to automatically transform a collection of scanned DjVu documents into animated GIFs for web preview.
 * 2. When you want to process only the first ten DjVu files in a folder to limit memory usage during batch conversion.
 * 3. When you must generate GIF versions of DjVu pages to embed in email newsletters that only support GIF images.
 * 4. When you are building a migration tool that converts legacy DjVu archives to a more widely supported GIF format for mobile apps.
 * 5. When you need a quick script that reads DjVu files from an input directory, saves GIFs to an output folder, and handles missing files gracefully.
 */
