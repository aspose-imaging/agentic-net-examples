// HOW-TO: Split Multi-Page TIFF Into Individual Frame Files In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputDir = "output";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Aspose.Imaging.FileFormats.Tiff.TiffImage tiffImage = (Aspose.Imaging.FileFormats.Tiff.TiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int index = 0;
                foreach (Aspose.Imaging.FileFormats.Tiff.TiffFrame frame in tiffImage.Frames)
                {
                    string outputPath = Path.Combine(outputDir, $"frame_{index}.tif");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    TiffOptions options = new TiffOptions(TiffExpectedFormat.Default);
                    using (Aspose.Imaging.FileFormats.Tiff.TiffImage newTiff = (Aspose.Imaging.FileFormats.Tiff.TiffImage)Aspose.Imaging.Image.Create(options, frame.Width, frame.Height))
                    {
                        Aspose.Imaging.Color[] pixels = ((Aspose.Imaging.RasterImage)frame).LoadPixels(frame.Bounds);
                        newTiff.SavePixels(newTiff.Bounds, pixels);
                        newTiff.Save(outputPath);
                    }

                    index++;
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
 * 1. When you receive a multi-page scanned document as a TIFF and need to extract each page as a separate file for individual processing or archiving.
 * 2. When a printing workflow requires sending each TIFF frame to a different printer queue, so you must split the source TIFF into per-frame files.
 * 3. When a web application must display or download individual pages of a multi-frame TIFF as separate images for user interaction.
 * 4. When performing OCR or image analysis on each page of a multi-page TIFF, you need to isolate frames into separate TIFF files before feeding them to the engine.
 * 5. When converting a multi-page medical imaging TIFF into separate files to comply with DICOM storage rules that expect one image per file.
 */
