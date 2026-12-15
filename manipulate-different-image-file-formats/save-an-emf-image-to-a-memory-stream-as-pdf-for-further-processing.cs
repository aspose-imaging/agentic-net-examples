// HOW-TO: Convert EMF File to PDF in Memory Stream Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.emf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        image.Save(memoryStream, pdfOptions);
                    }

                    Console.WriteLine($"PDF saved to memory stream, size: {memoryStream.Length} bytes");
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
 * 1. When you need to embed a vector EMF logo into a PDF report without writing intermediate files to disk.
 * 2. When a web service must receive an EMF image, convert it to PDF, and send the PDF bytes over a network stream.
 * 3. When generating printable invoices that include EMF graphics, you can convert them to PDF in memory for fast PDF merging.
 * 4. When performing batch processing of EMF diagrams and storing the resulting PDFs directly in a database BLOB column.
 * 5. When creating a PDF preview of an EMF file in a Windows application without creating temporary files on the file system.
 */
