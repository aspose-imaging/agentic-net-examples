// HOW-TO: Convert APNG to Multi‑Page TIFF with Separate Frames in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.apng";
            string outputPath = "output\\output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (ApngImage apng = (ApngImage)Image.Load(inputPath))
            {
                int width = apng.Width;
                int height = apng.Height;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                using (TiffImage tiff = (TiffImage)Image.Create(tiffOptions, width, height))
                {
                    for (int i = 0; i < apng.PageCount; i++)
                    {
                        using (RasterImage frameRaster = (RasterImage)apng.Pages[i])
                        {
                            if (i == 0)
                            {
                                tiff.SavePixels(tiff.ActiveFrame.Bounds, frameRaster.LoadPixels(frameRaster.Bounds));
                            }
                            else
                            {
                                tiff.AddFrame(new TiffFrame(tiffOptions, width, height));
                                TiffFrame newFrame = tiff.Frames[i];
                                tiff.SavePixels(newFrame.Bounds, frameRaster.LoadPixels(frameRaster.Bounds));
                            }
                        }
                    }

                    tiff.Save(outputPath);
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
 * 1. When you need to extract each frame of an animated PNG and store them as pages in a single TIFF file for archival or printing purposes.
 * 2. When a web application must convert uploaded APNG animations into multi‑page TIFFs to be processed by legacy document management systems.
 * 3. When generating a PDF report that requires each animation frame as a separate high‑resolution TIFF page using C#.
 * 4. When automating a workflow that transforms APNG assets into TIFF stacks for use in medical imaging or GIS software that only accepts TIFF.
 * 5. When creating a batch job that converts a collection of APNG icons into multi‑page TIFFs for inclusion in a print catalog.
 */
