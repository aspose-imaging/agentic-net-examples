// HOW-TO: Split Multi‑Page EMF into Separate 300 DPI PNGs in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipageImage)
                {
                    for (int i = 0; i < multipageImage.PageCount; i++)
                    {
                        Image page = multipageImage.Pages[i];
                        string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        PngOptions options = new PngOptions
                        {
                            ResolutionSettings = new ResolutionSetting(300, 300)
                        };
                        page.Save(outputPath, options);
                    }
                }
                else
                {
                    // Single-page EMF handling
                    string outputPath = Path.Combine(outputDirectory, "page_1.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    PngOptions options = new PngOptions
                    {
                        ResolutionSettings = new ResolutionSetting(300, 300)
                    };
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
 * 1. When you need to convert each page of a multi‑page EMF vector file into high‑resolution PNG images for web publishing.
 * 2. When generating printable assets from EMF diagrams and require 300 DPI PNGs for accurate scaling.
 * 3. When extracting individual pages from a multi‑page EMF report to embed them in a PowerPoint presentation as raster images.
 * 4. When automating a batch process that converts legacy EMF drawings into PNG thumbnails for a document management system.
 * 5. When creating separate PNG files from a single EMF file to feed into a machine‑learning pipeline that expects raster images at a specific resolution.
 */
