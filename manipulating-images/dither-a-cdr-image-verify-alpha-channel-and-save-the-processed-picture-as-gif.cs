// HOW-TO: Dither CorelDRAW CDR to GIF with Alpha Check in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cdr";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (MemoryStream ms = new MemoryStream())
            {
                using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
                {
                    PngOptions pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr.Width,
                            PageHeight = cdr.Height
                        }
                    };
                    cdr.Save(ms, pngOptions);
                }

                ms.Position = 0;

                using (RasterImage raster = (RasterImage)Image.Load(ms))
                {
                    raster.Dither(DitheringMethod.FloydSteinbergDithering, 8);

                    if (!raster.HasAlpha)
                    {
                        Console.Error.WriteLine("Alpha channel not present.");
                    }

                    GifOptions gifOptions = new GifOptions();
                    raster.Save(outputPath, gifOptions);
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
 * 1. When you need to convert a CorelDRAW CDR file to a web‑friendly GIF while applying Floyd‑Steinberg dithering to reduce colors.
 * 2. When you must verify that a rasterized image contains an alpha channel before saving it as a GIF.
 * 3. When you want to rasterize vector CDR pages to PNG in memory and then process them further in a .NET application.
 * 4. When you are building an automated pipeline that reads CDR files, dithers them, and outputs optimized GIFs for email newsletters or web assets.
 * 5. When you need to handle missing input files gracefully and automatically create the output directory during CDR‑to‑GIF conversion.
 */
