// HOW-TO: Batch Convert PNG Images to PDF and Zip in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.IO.Compression;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace BatchPngToPdf
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = "input";
                string outputZipPath = "output/converted.zip";

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputZipPath));

                using (MemoryStream zipMemory = new MemoryStream())
                {
                    using (ZipArchive zip = new ZipArchive(zipMemory, ZipArchiveMode.Create, true))
                    {
                        string[] pngFiles = Directory.GetFiles(inputFolder, "*.png");
                        foreach (string pngPath in pngFiles)
                        {
                            if (!File.Exists(pngPath))
                            {
                                Console.Error.WriteLine($"File not found: {pngPath}");
                                return;
                            }

                            using (Image image = Image.Load(pngPath))
                            {
                                using (MemoryStream pdfMemory = new MemoryStream())
                                {
                                    PdfOptions pdfOptions = new PdfOptions();
                                    image.Save(pdfMemory, pdfOptions);
                                    pdfMemory.Position = 0;

                                    string entryName = $"{Path.GetFileNameWithoutExtension(pngPath)}.pdf";
                                    ZipArchiveEntry entry = zip.CreateEntry(entryName);
                                    using (Stream entryStream = entry.Open())
                                    {
                                        pdfMemory.CopyTo(entryStream);
                                    }
                                }
                            }
                        }
                    }

                    zipMemory.Position = 0;
                    using (FileStream fileStream = new FileStream(outputZipPath, FileMode.Create, FileAccess.Write))
                    {
                        zipMemory.CopyTo(fileStream);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to turn a folder of PNG scans into individual PDF files and deliver them as a single downloadable ZIP archive.
 * 2. When an application must generate PDF versions of product photos on the fly and bundle them for batch download without writing temporary files to disk.
 * 3. When a web service has to compress user‑uploaded PNG receipts into PDFs for storage efficiency and then archive them for backup.
 * 4. When automating the creation of a PDF portfolio from PNG artwork and packaging the results for email attachment.
 * 5. When building a document management workflow that converts PNG screenshots to PDFs and stores them in a ZIP file for archival compliance.
 */
