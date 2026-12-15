// HOW-TO: Batch Convert EMF Files to PNG with Transparent Background in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputEmf";
            string outputFolder = "OutputPng";

            if (!Directory.Exists(inputFolder))
            {
                Directory.CreateDirectory(inputFolder);
                Console.WriteLine($"Input directory created at: {inputFolder}. Add EMF files and rerun.");
                return;
            }

            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            string[] emfFiles = Directory.GetFiles(inputFolder, "*.emf");
            foreach (string emfPath in emfFiles)
            {
                if (!File.Exists(emfPath))
                {
                    Console.Error.WriteLine($"File not found: {emfPath}");
                    continue;
                }

                DateTime start = DateTime.Now;

                using (Image image = Image.Load(emfPath))
                {
                    VectorImage vectorImage = image as VectorImage;
                    if (vectorImage != null)
                    {
                        vectorImage.RemoveBackground(new RemoveBackgroundSettings());
                    }

                    string fileName = Path.GetFileNameWithoutExtension(emfPath);
                    string outputPath = Path.Combine(outputFolder, fileName + ".png");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    PngOptions pngOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.Transparent,
                            PageSize = image.Size
                        }
                    };

                    image.Save(outputPath, pngOptions);
                }

                TimeSpan elapsed = DateTime.Now - start;
                Console.WriteLine($"Processed {Path.GetFileName(emfPath)} in {elapsed.TotalMilliseconds} ms");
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
 * 1. When you need to automatically convert a collection of Windows Metafile (EMF) graphics into PNG images for web display, preserving transparency.
 * 2. When you want to strip the background color from vector drawings before rasterizing them to PNG to reduce file size and improve visual integration.
 * 3. When processing batch image assets in a build pipeline, you require timing logs to monitor performance of each conversion.
 * 4. When integrating Aspose.Imaging into a C# application that must read EMF files from a folder, apply background removal, and save the results to a separate output directory.
 * 5. When creating a server‑side service that prepares printable vector graphics as PNG thumbnails with transparent backgrounds for a document management system.
 */
