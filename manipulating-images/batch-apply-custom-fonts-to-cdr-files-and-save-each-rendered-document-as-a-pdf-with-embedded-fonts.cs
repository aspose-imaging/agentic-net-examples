// HOW-TO: Batch Convert CDR to PDF with Custom Embedded Fonts in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");
            string fontDirectory = Path.Combine(baseDir, "Fonts");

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

            if (!Directory.Exists(fontDirectory))
            {
                Directory.CreateDirectory(fontDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.cdr");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var loadOptions = new LoadOptions();
                loadOptions.AddCustomFontSource((args) =>
                {
                    var result = new List<Aspose.Imaging.CustomFontHandler.CustomFontData>();
                    if (args.Length > 0)
                    {
                        string fontsPath = args[0]?.ToString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(fontsPath) && Directory.Exists(fontsPath))
                        {
                            foreach (var fontFile in Directory.GetFiles(fontsPath))
                            {
                                byte[] fontBytes = File.ReadAllBytes(fontFile);
                                string fontName = Path.GetFileNameWithoutExtension(fontFile);
                                result.Add(new Aspose.Imaging.CustomFontHandler.CustomFontData(fontName, fontBytes));
                            }
                        }
                    }
                    return result.ToArray();
                }, fontDirectory);

                using (Image image = Image.Load(inputPath, loadOptions))
                {
                    using (var pdfOptions = new PdfOptions())
                    {
                        pdfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.White,
                            PageWidth = image.Width,
                            PageHeight = image.Height,
                            TextRenderingHint = TextRenderingHint.SingleBitPerPixel,
                            SmoothingMode = SmoothingMode.None
                        };
                        image.Save(outputPath, pdfOptions);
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
 * 1. When a company needs to generate printable PDFs from a large collection of CorelDRAW files while ensuring brand‑specific fonts are embedded for consistent rendering.
 * 2. When an automated workflow must replace missing or outdated fonts in CDR documents before converting them to PDF for archival or distribution.
 * 3. When a desktop application processes user‑uploaded CDR designs and outputs PDFs that retain the exact typography across all devices.
 * 4. When a batch job runs nightly to convert newly added CDR assets into PDF catalogs, embedding custom corporate fonts to meet compliance standards.
 * 5. When a publishing system needs to render multiple CDR files as PDFs with embedded fonts to avoid font substitution errors in downstream PDF viewers.
 */
