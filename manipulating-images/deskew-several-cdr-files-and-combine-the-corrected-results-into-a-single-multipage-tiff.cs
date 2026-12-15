// HOW-TO: Deskew Multiple CDR Files and Merge into Single Multipage TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] cdrPaths = new string[]
            {
                "input1.cdr",
                "input2.cdr",
                "input3.cdr"
            };
            string outputPath = "output\\combined.tif";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            foreach (var path in cdrPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
            TiffImage tiffImage = null;
            bool first = true;

            foreach (var cdrPath in cdrPaths)
            {
                using (CdrImage cdr = (CdrImage)Image.Load(cdrPath))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var pngOptions = new PngOptions
                        {
                            VectorRasterizationOptions = new CdrRasterizationOptions
                            {
                                PageWidth = cdr.Width,
                                PageHeight = cdr.Height
                            }
                        };
                        cdr.Save(ms, pngOptions);
                        ms.Position = 0;

                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            raster.NormalizeAngle(false, Color.LightGray);
                            if (!raster.IsCached)
                            {
                                raster.CacheData();
                            }

                            if (first)
                            {
                                tiffImage = (TiffImage)Image.Create(tiffOptions, raster.Width, raster.Height);
                                tiffImage.Frames[0].SavePixels(tiffImage.Frames[0].Bounds, raster.LoadPixels(raster.Bounds));
                                first = false;
                            }
                            else
                            {
                                tiffImage.AddFrame(new TiffFrame(tiffOptions, raster.Width, raster.Height));
                                var frame = tiffImage.Frames[tiffImage.Frames.Count() - 1];
                                frame.SavePixels(frame.Bounds, raster.LoadPixels(raster.Bounds));
                            }
                        }
                    }
                }
            }

            if (tiffImage != null)
            {
                using (tiffImage)
                {
                    tiffImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to automatically correct the orientation of scanned CorelDRAW (CDR) pages before archiving them as a single multipage TIFF document.
 * 2. When a batch of CDR drawings must be combined into one searchable TIFF for inclusion in a PDF or document management system.
 * 3. When you want to preprocess CDR artwork by deskewing each page and then create a compressed LZW RGB TIFF for efficient storage.
 * 4. When an application must validate the existence of multiple CDR files, normalize their angles, and output a consolidated TIFF for printing workflows.
 * 5. When you are building a C# utility that converts vector CDR files to raster PNG, deskews them, and merges the results into a multi‑page TIFF for downstream image analysis.
 */
