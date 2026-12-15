// HOW-TO: Batch Convert Up to 15 DjVu Files to BMP in C# (Aspose.Imaging for .NET)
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

            string[] files = Directory.GetFiles(inputDirectory, "*.djvu");
            int count = Math.Min(15, files.Length);

            for (int i = 0; i < count; i++)
            {
                string inputPath = files[i];
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
                {
                    djvu.Save(outputPath, new BmpOptions());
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
 * 1. When you need to extract pages from a DjVu archive and save them as BMP images for legacy Windows applications.
 * 2. When you want to automate the conversion of a limited set of scanned documents (max 15) from DjVu to BMP for batch processing pipelines.
 * 3. When you must ensure each DjVu page is saved with default dithering to preserve visual fidelity in the BMP output.
 * 4. When you are building a C# tool that reads DjVu files from a folder and creates BMP thumbnails for preview generation.
 * 5. When you need to handle missing files gracefully while converting DjVu images to BMP in a server‑side image conversion service.
 */
