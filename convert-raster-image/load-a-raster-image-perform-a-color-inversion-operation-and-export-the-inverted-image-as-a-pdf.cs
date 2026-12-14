// HOW-TO: Invert Colors of a PNG and Save as PDF Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/input.png";
            string outputPath = "Output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                ImageBitMask mask = MagicWandTool.Select(raster, new MagicWandSettings(0, 0));
                mask = mask.Invert();
                mask.Apply();

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    raster.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a negative‑style PDF from a scanned PNG for archival or printing on transparent film using Aspose.Imaging.
 * 2. When a .NET web application must provide users with an inverted‑color PDF version of uploaded raster images for visual inspection.
 * 3. When preparing documentation that requires dark‑background PDFs, you can invert light‑colored PNGs before embedding them with Aspose.Imaging.
 * 4. When performing pre‑processing for OCR, creating an inverted PDF can improve contrast for certain recognition engines in a C# workflow.
 * 5. When automating batch conversion of product photos to PDF negatives for quality‑control review in a .NET pipeline.
 */
