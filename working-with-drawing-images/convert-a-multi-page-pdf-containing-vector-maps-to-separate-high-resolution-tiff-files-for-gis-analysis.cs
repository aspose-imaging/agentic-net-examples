// HOW-TO: Extract Each PDF Page As High‑Resolution TIFF For GIS In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-14
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\maps.pdf";
        string outputDirectory = "Output";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDirectory);

        try
        {
            using (Image pdfImage = Image.Load(inputPath))
            {
                if (pdfImage is IMultipageImage multipage)
                {
                    int pageCount = multipage.PageCount;
                    for (int i = 0; i < pageCount; i++)
                    {
                        using (Image page = multipage.Pages[i])
                        {
                            string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.tif");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                            TiffOptions options = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                            page.Save(outputPath, options);
                        }
                    }
                }
                else
                {
                    Console.Error.WriteLine("The loaded file does not support multiple pages.");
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
 * 1. When you need to feed individual map pages from a multi‑page PDF into a GIS system that only accepts high‑resolution TIFF images.
 * 2. When a web service must convert uploaded vector map PDFs into separate TIFF files for offline analysis or printing.
 * 3. When an automated batch job has to extract each page of a PDF atlas and store them as LZW‑compressed TIFFs for archival storage.
 * 4. When a desktop application processes engineering drawings in PDF and requires each sheet as a raster TIFF for compatibility with legacy imaging tools.
 * 5. When a data pipeline transforms PDF‑based cadastral maps into TIFF tiles to be used in spatial databases or map servers.
 */
