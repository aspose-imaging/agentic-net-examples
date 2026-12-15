// HOW-TO: Convert Selected Pages of Multiple DjVu Files to PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new[] { "Input/file1.djvu", "Input/file2.djvu" };
            string outputDir = "Output";

            Directory.CreateDirectory(outputDir);

            foreach (var inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                var loadOptions = new LoadOptions { BufferSizeHint = 1024 * 1024 };

                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath, loadOptions))
                {
                    int startPage = 0;
                    int endPage = Math.Min(2, djvu.PageCount - 1);
                    var pageRange = new IntRange(startPage, endPage);

                    var pdfOptions = new PdfOptions();
                    pdfOptions.MultiPageOptions = new DjvuMultiPageOptions(pageRange);

                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + "_pages.pdf");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    djvu.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract the first few pages from several DjVu documents and create separate PDF files without loading the entire files into memory.
 * 2. When processing large DjVu archives on a server with limited RAM, using a buffer hint to keep memory usage low while converting pages to PDF.
 * 3. When automating batch conversion of DjVu manuals into PDF previews for a web portal, selecting only the introductory pages for faster download.
 * 4. When integrating Aspose.Imaging into a document‑management workflow that requires saving specific DjVu page ranges as PDFs for archival compliance.
 * 5. When developing a desktop utility that scans a folder of DjVu files, converts a defined page range to PDF, and cleans up resources after each conversion.
 */
