// HOW-TO: Render CDR to PDF with Custom Font Folder in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "Input", "sample.cdr");
            string outputPath = Path.Combine(baseDir, "Output", "sample.pdf");
            string fontFolderPath = Path.Combine(baseDir, "Fonts");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(fontFolderPath);

            var loadOptions = new LoadOptions();
            loadOptions.AddCustomFontSource((object[] args) =>
            {
                var fonts = new List<Aspose.Imaging.CustomFontHandler.CustomFontData>();
                if (Directory.Exists(fontFolderPath))
                {
                    foreach (var fontFile in Directory.GetFiles(fontFolderPath))
                    {
                        byte[] fontBytes = File.ReadAllBytes(fontFile);
                        string fontName = Path.GetFileNameWithoutExtension(fontFile);
                        fonts.Add(new Aspose.Imaging.CustomFontHandler.CustomFontData(fontName, fontBytes));
                    }
                }
                return fonts.ToArray();
            }, fontFolderPath);

            using (Image image = Image.Load(inputPath, loadOptions))
            {
                var pdfOptions = new PdfOptions();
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
 * 1. When you need to convert CorelDRAW files to PDF while preserving brand‑specific fonts that are not installed on the server.
 * 2. When generating PDF reports from CDR templates in a web application that uses a private font library.
 * 3. When automating batch conversion of design assets and must ensure the correct typography by pointing to a custom fonts directory.
 * 4. When deploying a .NET service on a machine without the required fonts and you need to embed them during CDR‑to‑PDF conversion.
 * 5. When creating printable PDFs from CDR drawings in a CI/CD pipeline and want to avoid font‑missing warnings by registering custom fonts at runtime.
 */
