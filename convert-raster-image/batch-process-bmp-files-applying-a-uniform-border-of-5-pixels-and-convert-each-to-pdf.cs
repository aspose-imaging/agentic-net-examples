// HOW-TO: Add 5‑Pixel Border to BMP Images and Convert to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] bmpFiles = Directory.GetFiles(inputDirectory, "*.bmp");
            foreach (string bmpFile in bmpFiles)
            {
                if (!File.Exists(bmpFile))
                {
                    Console.Error.WriteLine($"File not found: {bmpFile}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(bmpFile);
                string tempPngPath = Path.Combine(outputDirectory, fileNameWithoutExt + "_temp.png");
                string pdfPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");

                Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));
                Directory.CreateDirectory(Path.GetDirectoryName(pdfPath));

                using (RasterImage original = (RasterImage)Image.Load(bmpFile))
                {
                    int border = 5;
                    int newWidth = original.Width + border * 2;
                    int newHeight = original.Height + border * 2;

                    Source tempSource = new FileCreateSource(tempPngPath, false);
                    PngOptions pngOptions = new PngOptions() { Source = tempSource };
                    using (RasterImage canvas = (RasterImage)Image.Create(pngOptions, newWidth, newHeight))
                    {
                        int[] whitePixels = Enumerable.Repeat(Aspose.Imaging.Color.White.ToArgb(), newWidth * newHeight).ToArray();
                        canvas.SaveArgb32Pixels(new Rectangle(0, 0, newWidth, newHeight), whitePixels);

                        Rectangle destRect = new Rectangle(border, border, original.Width, original.Height);
                        canvas.SaveArgb32Pixels(destRect, original.LoadArgb32Pixels(original.Bounds));

                        canvas.Save();
                    }
                }

                using (RasterImage finalImage = (RasterImage)Image.Load(tempPngPath))
                {
                    PdfOptions pdfOptions = new PdfOptions();
                    finalImage.Save(pdfPath, pdfOptions);
                }

                if (File.Exists(tempPngPath))
                {
                    File.Delete(tempPngPath);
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
 * 1. When you need to prepare a set of BMP scans for printing by adding a uniform margin and saving them as PDFs for easy distribution.
 * 2. When an application must automatically process incoming BMP assets, pad them with a 5‑pixel frame, and generate PDF reports without manual intervention.
 * 3. When a document management system requires BMP graphics to be standardized with a border before archiving them as searchable PDF files.
 * 4. When a batch conversion tool is needed to turn legacy BMP icons into PDF brochures while ensuring consistent spacing around each image.
 * 5. When a workflow automates the creation of printable PDFs from BMP screenshots, adding a small border to improve visual alignment on the page.
 */
