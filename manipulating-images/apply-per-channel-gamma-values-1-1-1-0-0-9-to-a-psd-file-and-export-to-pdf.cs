// HOW-TO: Apply Per Channel Gamma to PSD and Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "Input/sample.psd";
                string outputPath = "Output/result.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = (RasterImage)image;
                    if (!raster.IsCached)
                    {
                        raster.CacheData();
                    }

                    raster.AdjustGamma(1.1f, 1.0f, 0.9f);

                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        image.Save(outputPath, pdfOptions);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to correct the red, green, and blue channel brightness of a Photoshop PSD before generating a print‑ready PDF, this code adjusts each channel’s gamma and saves the result.
 * 2. When creating a PDF catalog of design assets, you can use per‑channel gamma correction to ensure colors appear consistent across different devices.
 * 3. When a workflow requires reducing over‑exposed highlights in a PSD, applying a lower gamma to the blue channel while keeping others unchanged prepares the image for PDF export.
 * 4. When automating batch conversion of PSD files to PDFs, this snippet lets you fine‑tune each channel’s gamma to match brand color standards before saving.
 * 5. When a developer must embed color‑balanced PSD graphics into a PDF report, per‑channel gamma adjustment ensures the final PDF displays accurate visual tones.
 */
