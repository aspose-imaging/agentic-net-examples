// HOW-TO: Extract Embedded Raster Images From SVG And Save To Folder In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputFolder = "extracted_images";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputFolder);

            using (Image image = Image.Load(inputPath))
            {
                var vectorImage = image as VectorImage;
                if (vectorImage == null)
                {
                    Console.Error.WriteLine("The input file is not a vector image.");
                    return;
                }

                var embeddedImages = vectorImage.GetEmbeddedImages();
                int i = 0;
                foreach (var embedded in embeddedImages)
                {
                    using (embedded)
                    {
                        string extension;
                        switch (embedded.Image.FileFormat)
                        {
                            case FileFormat.Jpeg:
                                extension = ".jpg";
                                break;
                            case FileFormat.Png:
                                extension = ".png";
                                break;
                            case FileFormat.Bmp:
                                extension = ".bmp";
                                break;
                            default:
                                extension = "." + embedded.Image.FileFormat.ToString().ToLower();
                                break;
                        }

                        string fileName = $"image_{i}{extension}";
                        string outPath = Path.Combine(outputFolder, fileName);
                        embedded.Image.Save(outPath);
                        i++;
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
 * 1. When you need to retrieve all JPEG, PNG, or BMP images embedded in an SVG for further editing or analysis using C# and Aspose.Imaging.
 * 2. When you are building a C# tool that separates raster assets from vector graphics so they can be used independently in web or mobile applications.
 * 3. When you must archive the original raster resources extracted from an SVG into a ZIP file while preserving their original names.
 * 4. When you want to verify that an SVG contains the expected embedded images before it is processed in an automated pipeline.
 * 5. When you are automating the creation of an asset library by extracting design images from SVG icons for a sprite sheet.
 */
