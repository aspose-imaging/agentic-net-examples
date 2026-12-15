// HOW-TO: Batch Convert DjVu Pages to PNG Using Rectangle Crop in C# (Aspose.Imaging for .NET)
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

            string[] files = Directory.GetFiles(inputDirectory, "*.djvu");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
                {
                    Rectangle rect = new Rectangle(0, 0, 200, 200);

                    for (int i = 0; i < djvu.Pages.Length; i++)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(inputPath);
                        string outputPath = Path.Combine(outputDirectory, $"{fileName}_page{i}.png");

                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        DjvuMultiPageOptions multiPageOptions = new DjvuMultiPageOptions(i, rect);
                        PngOptions pngOptions = new PngOptions
                        {
                            MultiPageOptions = multiPageOptions
                        };

                        djvu.Save(outputPath, pngOptions);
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
 * 1. When you need to extract and save specific regions from every page of multiple DjVu documents as separate PNG files for a digital archive.
 * 2. When a web application must generate thumbnail previews of the top‑left 200×200 pixels of each DjVu page for faster loading.
 * 3. When an OCR pipeline requires only a cropped portion of each DjVu page to be converted to PNG before text recognition.
 * 4. When a reporting tool has to batch‑process scanned DjVu files and output each selected area as PNG images for inclusion in PDFs.
 * 5. When a mobile app needs to download DjVu files, slice a defined rectangle from each page, and store the results as PNGs for offline viewing.
 */
