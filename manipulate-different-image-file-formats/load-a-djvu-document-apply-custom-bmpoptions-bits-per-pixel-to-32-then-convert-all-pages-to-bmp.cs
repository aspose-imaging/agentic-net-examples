// HOW-TO: Convert DjVu Document Pages To 32‑Bit BMP Images In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.djvu";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (DjvuImage djvu = (DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int pageCount = djvu.Pages.Length;
                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"page_{i + 1}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    BmpOptions bmpOptions = new BmpOptions();
                    bmpOptions.BitsPerPixel = 32;
                    bmpOptions.MultiPageOptions = new DjvuMultiPageOptions(i);

                    djvu.Save(outputPath, bmpOptions);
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
 * 1. When you need to extract each page of a multi‑page DjVu file as high‑color BMP files for legacy Windows applications.
 * 2. When a workflow requires converting scanned DjVu documents to 32‑bit BMPs to preserve transparency and color depth before further image processing.
 * 3. When integrating Aspose.Imaging into a C# service that archives DjVu pages as BMPs for compatibility with software that only reads BMP format.
 * 4. When preparing DjVu pages for printing on devices that accept only BMP files with a specific bits‑per‑pixel setting.
 * 5. When automating batch conversion of DjVu archives to BMP images to enable pixel‑accurate analysis in .NET image‑analysis tools.
 */
