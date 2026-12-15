// HOW-TO: Crop CorelDRAW File to 200x200 and Save as GIF in C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input\\sample.cdr";
        string outputPath = "Output\\output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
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
                        var cropRect = new Rectangle(0, 0, 200, 200);
                        raster.Crop(cropRect);
                        var gifOptions = new GifOptions();
                        raster.Save(outputPath, gifOptions);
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
 * 1. When you need to generate a small thumbnail GIF from a large CorelDRAW (CDR) illustration for web previews.
 * 2. When an automated workflow must convert vector CDR pages to raster GIFs with a fixed 200 × 200 size for email newsletters.
 * 3. When a desktop application has to extract a specific region of a CDR file and deliver it as a lightweight animated‑compatible GIF.
 * 4. When a server‑side service processes user‑uploaded CDR files, crops them to a square area, and stores the result as GIF for caching.
 * 5. When you want to rasterize a CDR document to PNG in memory first, then crop and save it as GIF without creating intermediate files on disk.
 */
