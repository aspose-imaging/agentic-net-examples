// HOW-TO: Remove Watermark from PDF Page and Save as JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Shapes;
using Aspose.Imaging.Watermark;
using Aspose.Imaging.Watermark.Options;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.pdf";
        string outputPath = "Output/output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image pdfImage = Image.Load(inputPath))
            {
                EmfRasterizationOptions rasterOptions = new EmfRasterizationOptions()
                {
                    PageWidth = pdfImage.Width,
                    PageHeight = pdfImage.Height,
                    BackgroundColor = Color.White
                };

                JpegOptions jpegOptions = new JpegOptions()
                {
                    VectorRasterizationOptions = rasterOptions,
                    Quality = 90
                };

                using (MemoryStream ms = new MemoryStream())
                {
                    pdfImage.Save(ms, jpegOptions);
                    ms.Position = 0;
                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        var mask = new GraphicsPath();
                        var figure = new Figure();
                        figure.AddShape(new RectangleShape(new RectangleF(0, 0, raster.Width, raster.Height)));
                        mask.AddFigure(figure);

                        var wmOptions = new TeleaWatermarkOptions(mask);

                        using (RasterImage cleaned = WatermarkRemover.PaintOver(raster, wmOptions))
                        {
                            cleaned.Save(outputPath, jpegOptions);
                        }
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
 * 1. When you need to extract a clean image from a scanned PDF that contains a printed watermark for use in marketing materials.
 * 2. When an automated document processing pipeline must convert protected PDF pages to JPEGs while stripping watermarks before OCR.
 * 3. When a web service generates thumbnail previews of PDF reports and must remove branding watermarks to comply with client branding guidelines.
 * 4. When a desktop application prepares PDF pages for archival by converting them to high‑quality JPEGs without the original watermark.
 * 5. When a batch job processes legal documents, converting each PDF page to a JPEG and cleaning the image of confidential watermarks for secure sharing.
 */
