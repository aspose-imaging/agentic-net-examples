// HOW-TO: Batch Convert SVG Files to PDF with Footer Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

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

            string[] files = Directory.GetFiles(inputDirectory, "*.svg");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image svgImage = Image.Load(inputPath))
                {
                    using (MemoryStream pngStream = new MemoryStream())
                    {
                        var pngOptions = new PngOptions();
                        svgImage.Save(pngStream, pngOptions);
                        pngStream.Position = 0;

                        using (Image pngImg = Image.Load(pngStream))
                        {
                            RasterImage raster = (RasterImage)pngImg;
                            Graphics graphics = new Graphics(raster);
                            graphics.BeginUpdate();

                            Font font = new Font("Arial", 12);
                            SolidBrush brush = new SolidBrush(Color.Black);
                            float x = 10;
                            float y = raster.Height - 20;
                            graphics.DrawString(fileName, font, brush, new PointF(x, y));

                            graphics.EndUpdate();

                            var pdfOptions = new PdfOptions();
                            raster.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate printable PDFs from a collection of SVG icons and automatically label each page with the original file name.
 * 2. When a reporting system must batch‑process vector graphics stored as SVG and add a footer for traceability before archiving them as PDFs.
 * 3. When an e‑commerce platform wants to convert product SVG illustrations to PDF catalogs, inserting the SKU (file name) as a footer on each page.
 * 4. When a documentation pipeline requires converting design assets from SVG to PDF while preserving the source name for version control.
 * 5. When a desktop utility must automate the conversion of user‑uploaded SVG drawings to PDF documents and include the filename as a reference footer.
 */
