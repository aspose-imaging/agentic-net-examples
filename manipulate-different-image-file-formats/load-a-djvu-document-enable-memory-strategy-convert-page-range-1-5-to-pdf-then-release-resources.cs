// HOW-TO: Convert Specific DjVu Pages to PDF with Memory Buffer in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\sample.djvu";
            string outputPath = "Output\\output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new LoadOptions { BufferSizeHint = 1024 * 1024 };
            using (DjvuImage image = (DjvuImage)Image.Load(inputPath, loadOptions))
            {
                var pdfOptions = new PdfOptions();
                pdfOptions.MultiPageOptions = new DjvuMultiPageOptions(new IntRange(1, 5));
                image.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract only the first few pages of a large DjVu document and save them as a lightweight PDF for quick preview.
 * 2. When processing DjVu files on a server with limited RAM, setting a buffer size helps prevent out‑of‑memory errors during conversion.
 * 3. When integrating document conversion into a C# application that must generate PDFs from DjVu archives for archival or sharing purposes.
 * 4. When you want to automate batch conversion of selected DjVu pages to PDF while ensuring the output folder is created automatically.
 * 5. When handling DjVu files that may be missing or corrupted, the code’s error handling provides graceful fallback without crashing the application.
 */
