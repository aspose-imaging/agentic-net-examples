// HOW-TO: Convert Multiple JPEGs to Grayscale and Merge Horizontally into PDF in C# (Aspose.Imaging for .NET)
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
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add JPEG files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            List<string> imagePaths = new List<string>();
            imagePaths.AddRange(Directory.GetFiles(inputDirectory, "*.jpg"));
            imagePaths.AddRange(Directory.GetFiles(inputDirectory, "*.jpeg"));

            if (imagePaths.Count == 0)
            {
                Console.WriteLine("No JPEG files found in the input directory.");
                return;
            }

            List<Aspose.Imaging.Size> sizes = new List<Aspose.Imaging.Size>();

            foreach (string path in imagePaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }

                using (RasterImage img = (RasterImage)Image.Load(path))
                {
                    img.Grayscale();
                    sizes.Add(img.Size);
                }
            }

            int canvasWidth = 0;
            int canvasHeight = 0;
            foreach (var sz in sizes)
            {
                canvasWidth += sz.Width;
                if (sz.Height > canvasHeight) canvasHeight = sz.Height;
            }

            string outputPdfPath = Path.Combine(outputDirectory, "merged.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

            Source canvasSource = new FileCreateSource(Path.Combine(outputDirectory, "temp.jpg"), false);
            JpegOptions canvasOptions = new JpegOptions() { Source = canvasSource, Quality = 100 };

            using (JpegImage canvas = (JpegImage)Image.Create(canvasOptions, canvasWidth, canvasHeight))
            {
                int offsetX = 0;
                foreach (string path in imagePaths)
                {
                    using (RasterImage img = (RasterImage)Image.Load(path))
                    {
                        img.Grayscale();
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }

                PdfOptions pdfOptions = new PdfOptions();
                canvas.Save(outputPdfPath, pdfOptions);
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
 * 1. When you need to create a printable PDF catalog from a series of color JPEG photos by first converting them to black‑and‑white and placing them side‑by‑side.
 * 2. When generating a PDF report that combines scanned JPEG documents in grayscale to reduce file size while preserving layout.
 * 3. When building an automated workflow that normalizes incoming JPEG images to grayscale before stitching them horizontally for archival PDF storage.
 * 4. When developing a web service that receives user‑uploaded JPEGs, applies a grayscale filter, and returns a single PDF with the images aligned in a single row.
 * 5. When preparing legal evidence PDFs where each JPEG must be converted to grayscale for consistency and merged horizontally to maintain chronological order.
 */
