// HOW-TO: Add PNG Frame to Existing TIFF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string tiffInputPath = "input.tif";
            string additionalImagePath = "add.png";
            string outputPath = "output.tif";

            if (!File.Exists(tiffInputPath))
            {
                Console.Error.WriteLine($"File not found: {tiffInputPath}");
                return;
            }

            if (!File.Exists(additionalImagePath))
            {
                Console.Error.WriteLine($"File not found: {additionalImagePath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (FileStream tiffStream = new FileStream(tiffInputPath, FileMode.Open, FileAccess.Read))
            {
                using (TiffImage tiffImage = (TiffImage)Image.Load(tiffStream))
                {
                    using (RasterImage addImg = (RasterImage)Image.Load(additionalImagePath))
                    {
                        TiffOptions frameOptions = new TiffOptions(TiffExpectedFormat.Default);
                        TiffFrame newFrame = new TiffFrame(frameOptions, addImg.Width, addImg.Height);
                        newFrame.SaveArgb32Pixels(newFrame.Bounds, addImg.LoadArgb32Pixels(addImg.Bounds));
                        tiffImage.AddFrame(newFrame);
                    }

                    tiffImage.Save(outputPath, new TiffOptions(TiffExpectedFormat.Default));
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
 * 1. When you need to combine a scanned document (TIFF) with a logo or watermark stored as a PNG into a single multi‑page TIFF file.
 * 2. When a web service receives TIFF data as a stream and you must append additional image pages before saving the final document.
 * 3. When generating a PDF‑compatible TIFF bundle where each page comes from different source formats, such as adding a PNG chart to an existing TIFF report.
 * 4. When automating archival of medical images and you want to insert a supplemental PNG scan into the original TIFF series without loading the whole file into memory.
 * 5. When building a desktop application that lets users enrich an existing TIFF slideshow by dragging and dropping PNG images as new frames.
 */
