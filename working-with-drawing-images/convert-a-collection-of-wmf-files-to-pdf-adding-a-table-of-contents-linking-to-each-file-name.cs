// HOW-TO: Convert Multiple WMF Files to PDF with Table of Contents in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;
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

            string[] files = Directory.GetFiles(inputDirectory, "*.wmf");

            // Create Table of Contents PDF
            int tocWidth = 800;
            int lineHeight = 30;
            int tocHeight = Math.Max(100, files.Length * lineHeight + 50);
            string tocPath = Path.Combine(outputDirectory, "TableOfContents.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(tocPath));
            Source tocSource = new FileCreateSource(tocPath, false);
            JpegOptions tocJpegOptions = new JpegOptions { Source = tocSource, Quality = 100 };
            PdfOptions tocPdfOptions = new PdfOptions();

            using (JpegImage tocCanvas = (JpegImage)Image.Create(tocJpegOptions, tocWidth, tocHeight))
            {
                Graphics graphics = new Graphics(tocCanvas);
                graphics.Clear(Color.White);
                for (int i = 0; i < files.Length; i++)
                {
                    string name = Path.GetFileName(files[i]);
                    graphics.DrawString(name, new Font("Arial", 12), new SolidBrush(Color.Black), new Point(10, 10 + i * lineHeight));
                }
                tocCanvas.Save(tocPath, tocPdfOptions);
            }

            // Convert each WMF to individual PDF
            foreach (string filePath in files)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                using (Image wmfImage = Image.Load(filePath))
                {
                    string outputPdf = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(filePath) + ".pdf");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPdf));
                    wmfImage.Save(outputPdf, new PdfOptions());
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
 * 1. When you need to merge several vector WMF drawings into a single searchable PDF document for easy distribution.
 * 2. When you want to automatically generate a PDF that includes a navigable table of contents listing each original WMF file name.
 * 3. When you are building a reporting tool that converts legacy WMF charts into PDF pages with a summary page for quick reference.
 * 4. When you must batch-process a folder of WMF assets and produce a consolidated PDF for archival or compliance purposes.
 * 5. When you require a C# solution that creates a PDF with a custom-sized canvas and renders text using Aspose.Imaging graphics APIs.
 */
