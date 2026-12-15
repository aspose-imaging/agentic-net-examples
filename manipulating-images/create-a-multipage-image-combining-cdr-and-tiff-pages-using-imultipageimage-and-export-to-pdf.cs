// HOW-TO: Combine CDR and TIFF Pages into a Single PDF in C# (Aspose.Imaging for .NET)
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
            string cdrPath = "Input\\sample.cdr";
            string tiffPath = "Input\\sample.tiff";
            string outputPath = "Output\\combined.pdf";

            if (!File.Exists(cdrPath))
            {
                Console.Error.WriteLine($"File not found: {cdrPath}");
                return;
            }

            if (!File.Exists(tiffPath))
            {
                Console.Error.WriteLine($"File not found: {tiffPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image cdrImage = Image.Load(cdrPath))
            {
                using (Image tiffImage = Image.Load(tiffPath))
                {
                    List<Image> pages = new List<Image>();

                    if (cdrImage is IMultipageImage cdrMulti)
                    {
                        foreach (var page in cdrMulti.Pages)
                        {
                            pages.Add(page);
                        }
                    }
                    else
                    {
                        pages.Add(cdrImage);
                    }

                    if (tiffImage is IMultipageImage tiffMulti)
                    {
                        foreach (var page in tiffMulti.Pages)
                        {
                            pages.Add(page);
                        }
                    }
                    else
                    {
                        pages.Add(tiffImage);
                    }

                    using (Image combined = Image.Create(pages.ToArray(), true))
                    {
                        using (PdfOptions pdfOptions = new PdfOptions())
                        {
                            combined.Save(outputPath, pdfOptions);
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
 * 1. When you need to merge vector graphics from a CorelDRAW file and scanned images from a TIFF into one PDF report.
 * 2. When generating a multi‑page PDF brochure that includes both editable CDR artwork and multi‑page TIFF photographs.
 * 3. When automating document conversion to create a single PDF from mixed source formats for archiving.
 * 4. When building a server‑side service that consolidates design files and scanned documents into a PDF for client download.
 * 5. When preparing print‑ready PDFs that combine multi‑page CDR illustrations with multi‑page TIFF scans in a .NET application.
 */
