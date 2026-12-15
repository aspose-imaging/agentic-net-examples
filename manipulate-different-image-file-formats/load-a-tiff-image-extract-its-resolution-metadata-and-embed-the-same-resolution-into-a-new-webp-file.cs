// HOW-TO: Copy TIFF Resolution Metadata to WebP Image in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input/input.tif";
        string outputPath = "output/output.webp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image tiffImage = Aspose.Imaging.Image.Load(inputPath))
            {
                double xDpi = 96;
                double yDpi = 96;

                if (tiffImage is TiffImage ti)
                {
                    xDpi = ti.HorizontalResolution;
                    yDpi = ti.VerticalResolution;
                }

                WebPOptions webpOptions = new WebPOptions
                {
                    ResolutionSettings = new Aspose.Imaging.ResolutionSetting(xDpi, yDpi)
                };

                tiffImage.Save(outputPath, webpOptions);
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
 * 1. When you need to convert high‑resolution scanned TIFF documents to lightweight WebP files while keeping the original DPI for accurate printing or display.
 * 2. When a web application must serve images in WebP format but must preserve the source TIFF’s resolution metadata for downstream processing.
 * 3. When migrating a digital asset library from TIFF to WebP and you want to retain the original horizontal and vertical resolution values for consistency.
 * 4. When generating thumbnails in WebP from TIFF sources and the thumbnails must inherit the same DPI settings for correct sizing in PDF reports.
 * 5. When integrating Aspose.Imaging into a C# workflow that extracts TIFF metadata and embeds it into WebP files to meet compliance or archival standards.
 */
