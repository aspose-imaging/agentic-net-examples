// HOW-TO: Reduce Contrast of CDR Image, Check Transparency and Save as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/input.cdr";
            string outputPath = "output/output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    cdr.Save(ms, new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr.Width,
                            PageHeight = cdr.Height
                        }
                    });
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        raster.AdjustContrast(-0.5f);

                        int width = raster.Width;
                        int height = raster.Height;
                        var rect = new Rectangle(0, 0, width, height);
                        int[] pixels = new int[width * height];
                        raster.SaveArgb32Pixels(rect, pixels);

                        bool hasTransparency = false;
                        foreach (int p in pixels)
                        {
                            int alpha = (p >> 24) & 0xFF;
                            if (alpha != 255)
                            {
                                hasTransparency = true;
                                break;
                            }
                        }

                        if (hasTransparency)
                        {
                            Console.WriteLine("Image has transparency.");
                        }
                        else
                        {
                            Console.WriteLine("Image is fully opaque.");
                        }

                        raster.Save(outputPath, new GifOptions());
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
 * 1. When you need to lower the contrast of a CorelDRAW (CDR) graphic before converting it to a web‑friendly GIF while preserving any transparent areas.
 * 2. When an automated pipeline must verify that a converted image still contains alpha transparency after processing a CDR file.
 * 3. When you want to generate a muted‑color version of a logo stored in CDR format for use in low‑light UI themes.
 * 4. When a batch job has to rasterize vector CDR pages to PNG, adjust visual properties, and output them as static GIFs.
 * 5. When you are building a C# application that must ensure a CDR asset complies with accessibility guidelines by reducing contrast and confirming transparency before publishing.
 */
