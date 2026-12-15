// HOW-TO: Convert Multi‑Page EMF to Separate PNG Files in C# (Aspose.Imaging for .NET)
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

namespace EmfToPngConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.emf";
                string outputDirectory = "output";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure the output directory exists
                Directory.CreateDirectory(outputDirectory);

                using (Image image = Image.Load(inputPath))
                {
                    var multipage = image as Aspose.Imaging.IMultipageImage;
                    if (multipage != null)
                    {
                        int pageIndex = 0;
                        foreach (var page in multipage.Pages)
                        {
                            string outputPath = Path.Combine(outputDirectory, $"page_{pageIndex}.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                            var options = new PngOptions();
                            page.Save(outputPath, options);
                            pageIndex++;
                        }
                    }
                    else
                    {
                        // Single‑page EMF
                        string outputPath = Path.Combine(outputDirectory, "page_0.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        var options = new PngOptions();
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to extract each page of a multi‑page EMF report as individual PNG images for web preview.
 * 2. When converting vector engineering drawings stored in EMF into raster PNG thumbnails for a document management system.
 * 3. When generating separate PNG assets from a multi‑page EMF logo file to use in a mobile app’s image carousel.
 * 4. When processing batch EMF files to create page‑by‑page PNGs for printing or archival workflows.
 * 5. When handling single‑page EMF graphics but want a consistent C# code path that always outputs a PNG file.
 */
