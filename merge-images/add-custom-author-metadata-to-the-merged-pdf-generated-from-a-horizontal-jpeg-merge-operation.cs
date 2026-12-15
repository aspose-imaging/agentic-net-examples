// HOW-TO: Add Author Metadata to Horizontally Merged JPEG PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new string[]
            {
                "Input/image1.jpg",
                "Input/image2.jpg",
                "Input/image3.jpg"
            };

            foreach (string path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            string outputPath = "Output/merged.pdf";
            string tempCanvasPath = "Output/temp.jpg";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempCanvasPath));

            List<Size> sizes = new List<Size>();
            foreach (string path in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    sizes.Add(new Size(img.Width, img.Height));
                }
            }

            int totalWidth = sizes.Sum(s => s.Width);
            int maxHeight = sizes.Max(s => s.Height);

            FileCreateSource source = new FileCreateSource(tempCanvasPath, false);
            using (JpegOptions jpegOptions = new JpegOptions() { Source = source, Quality = 100 })
            {
                using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, totalWidth, maxHeight))
                {
                    int offsetX = 0;
                    foreach (string path in inputPaths)
                    {
                        using (RasterImage img = (RasterImage)Image.Load(path))
                        {
                            Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                            int[] pixels = img.LoadArgb32Pixels(img.Bounds);
                            canvas.SaveArgb32Pixels(bounds, pixels);
                            offsetX += img.Width;
                        }
                    }

                    canvas.Save();

                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                        pdfOptions.PdfDocumentInfo.Author = "Custom Author";
                        canvas.Save(outputPath, pdfOptions);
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
 * 1. When you need to combine several product photos side‑by‑side into a single PDF catalog and embed the creator’s name for copyright tracking.
 * 2. When generating a printable report that stitches landscape‑oriented JPEG screenshots into one page and requires author metadata for document management systems.
 * 3. When automating the creation of a PDF portfolio from multiple JPEG artwork files and want to record the artist’s name in the PDF properties.
 * 4. When building a batch process that merges scanned invoice images horizontally into a PDF and adds the accountant’s name as the author for audit trails.
 * 5. When developing a web service that returns a merged PDF of user‑uploaded JPEGs and must include custom author metadata to comply with corporate document policies.
 */
