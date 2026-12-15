// HOW-TO: Batch Extract Embedded Images from SVG and Save as PNG Thumbnails in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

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

            string[] files = Directory.GetFiles(inputDirectory, "*.svg");
            foreach (string filePath in files)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue;
                }

                using (Image image = Image.Load(filePath))
                {
                    var vectorImage = (VectorImage)image;
                    var embeddedImages = vectorImage.GetEmbeddedImages();
                    int index = 0;
                    foreach (var embedded in embeddedImages)
                    {
                        using (embedded)
                        {
                            string baseName = Path.GetFileNameWithoutExtension(filePath);
                            string outputPath = Path.Combine(outputDirectory, $"{baseName}_thumb_{index}.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                            using (Image embeddedImg = embedded.Image)
                            {
                                using (RasterImage raster = (RasterImage)embeddedImg)
                                {
                                    const int maxSize = 100;
                                    int thumbWidth = raster.Width;
                                    int thumbHeight = raster.Height;

                                    if (thumbWidth > thumbHeight)
                                    {
                                        if (thumbWidth > maxSize)
                                        {
                                            thumbHeight = thumbHeight * maxSize / thumbWidth;
                                            thumbWidth = maxSize;
                                        }
                                    }
                                    else
                                    {
                                        if (thumbHeight > maxSize)
                                        {
                                            thumbWidth = thumbWidth * maxSize / thumbHeight;
                                            thumbHeight = maxSize;
                                        }
                                    }

                                    raster.Resize(thumbWidth, thumbHeight, ResizeType.NearestNeighbourResample);
                                    PngOptions pngOptions = new PngOptions();
                                    raster.Save(outputPath, pngOptions);
                                }
                            }

                            index++;
                        }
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
 * 1. When you need to generate preview thumbnails for all raster graphics embedded in a collection of SVG icons for a web catalog.
 * 2. When you want to automate the extraction of embedded photos from SVG design files and convert them to PNG for use in a mobile app.
 * 3. When a CI pipeline must validate that every SVG in a repository contains correctly sized PNG representations of its embedded images.
 * 4. When you are building a reporting tool that displays small PNG snapshots of vector diagrams that contain raster logos.
 * 5. When you need to bulk‑process SVG assets from a designer’s folder, pulling out the raster layers and creating lightweight PNG thumbnails for faster loading.
 */
