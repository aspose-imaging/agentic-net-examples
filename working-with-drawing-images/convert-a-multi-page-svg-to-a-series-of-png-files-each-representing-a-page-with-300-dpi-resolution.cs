// HOW-TO: Convert Multi-Page SVG to High-Resolution PNG Images in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                if (image is Aspose.Imaging.IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        Aspose.Imaging.Image page = multipage.Pages[i];
                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        var pngOptions = new PngOptions
                        {
                            ResolutionSettings = new Aspose.Imaging.ResolutionSetting(300, 300)
                        };
                        page.Save(outputPath, pngOptions);
                        page.Dispose();
                    }
                }
                else
                {
                    string outputPath = Path.Combine(outputDir, "page_1.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var pngOptions = new PngOptions
                    {
                        ResolutionSettings = new Aspose.Imaging.ResolutionSetting(300, 300)
                    };
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to generate print‑ready PNG pages from a multi‑page SVG diagram for a reporting system.
 * 2. When an application must export each layer of a vector illustration as separate high‑resolution PNG files for a mobile app.
 * 3. When a server‑side service has to batch‑process SVG assets into 300 DPI PNGs for PDF generation.
 * 4. When you want to convert SVG icons into PNG thumbnails at a specific DPI for a UI asset pipeline.
 * 5. When a document workflow requires splitting a multi‑page SVG brochure into individual PNG pages for archival storage.
 */
