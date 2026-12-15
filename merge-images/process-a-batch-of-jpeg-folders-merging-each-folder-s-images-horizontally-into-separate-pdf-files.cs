// HOW-TO: Create Horizontal JPEG Image Strips and Save as PDFs in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputRoot = "Input";
            string outputRoot = "Output";

            if (!Directory.Exists(inputRoot))
            {
                Directory.CreateDirectory(inputRoot);
                Console.WriteLine($"Input directory created at: {inputRoot}. Add folders with JPEG images and rerun.");
                return;
            }

            if (!Directory.Exists(outputRoot))
            {
                Directory.CreateDirectory(outputRoot);
            }

            string[] subfolders = Directory.GetDirectories(inputRoot);
            foreach (string folderPath in subfolders)
            {
                string folderName = Path.GetFileName(folderPath);
                string outputPdfPath = Path.Combine(outputRoot, folderName + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

                string[] jpgFiles = Directory.GetFiles(folderPath, "*.jpg")
                    .Concat(Directory.GetFiles(folderPath, "*.jpeg"))
                    .ToArray();

                if (jpgFiles.Length == 0)
                {
                    Console.WriteLine($"No JPEG files found in folder: {folderPath}");
                    continue;
                }

                List<Size> sizes = new List<Size>();
                foreach (string imgPath in jpgFiles)
                {
                    if (!File.Exists(imgPath))
                    {
                        Console.Error.WriteLine($"File not found: {imgPath}");
                        return;
                    }

                    using (RasterImage img = (RasterImage)Image.Load(imgPath))
                    {
                        sizes.Add(new Size(img.Width, img.Height));
                    }
                }

                int totalWidth = sizes.Sum(s => s.Width);
                int maxHeight = sizes.Max(s => s.Height);

                JpegOptions canvasOptions = new JpegOptions();
                using (JpegImage canvas = (JpegImage)Image.Create(canvasOptions, totalWidth, maxHeight))
                {
                    int offsetX = 0;
                    foreach (string imgPath in jpgFiles)
                    {
                        if (!File.Exists(imgPath))
                        {
                            Console.Error.WriteLine($"File not found: {imgPath}");
                            return;
                        }

                        using (RasterImage img = (RasterImage)Image.Load(imgPath))
                        {
                            Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                            canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                            offsetX += img.Width;
                        }
                    }

                    PdfOptions pdfOptions = new PdfOptions();
                    canvas.Save(outputPdfPath, pdfOptions);
                }

                Console.WriteLine($"Created PDF: {outputPdfPath}");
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
 * 1. When you need to automatically combine all JPEG photos in each client‑specific folder into a single side‑by‑side PDF catalog for easy distribution.
 * 2. When a photo‑archiving system must generate printable PDF spreads from daily batches of scanned JPEG receipts stored in separate directories.
 * 3. When an e‑commerce platform wants to produce a PDF brochure that shows product images placed horizontally for each category folder.
 * 4. When a legal firm requires a script to merge scanned JPEG pages of contracts, stored per case folder, into a single PDF document for each case.
 * 5. When a marketing team wants to create horizontal image roll‑outs from campaign JPEG assets, outputting one PDF per campaign folder for quick review.
 */
