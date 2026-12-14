// HOW-TO: Crop Central 10 Percent of PNG and Save as PDF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("The input file is not a raster image.");
                    return;
                }

                int width = raster.Width;
                int height = raster.Height;

                int cropWidth = (int)(width * 0.10);
                int cropHeight = (int)(height * 0.10);
                int left = (width - cropWidth) / 2;
                int top = (height - cropHeight) / 2;

                raster.Crop(new Rectangle(left, top, cropWidth, cropHeight));

                var pdfOptions = new PdfOptions();
                raster.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract a focused portion of a high‑resolution PNG for inclusion in a PDF report.
 * 2. When generating printable thumbnails from product images by cropping the center 10 % and converting them to PDF.
 * 3. When creating a PDF preview of a specific area of a scanned PNG map for GIS applications.
 * 4. When automating the conversion of a selected region of a PNG logo into a PDF for branding assets.
 * 5. When building a batch process that isolates the central detail of PNG screenshots and saves them as PDFs for documentation.
 */
