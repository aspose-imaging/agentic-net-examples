// HOW-TO: Create Multipage PDF From Multiple CDR Files In C# (Aspose.Imaging for .NET)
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
            string[] inputPaths = { "Input/file1.cdr", "Input/file2.cdr", "Input/file3.cdr" };
            string outputPath = "Output/merged.pdf";

            foreach (var path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var images = new List<Image>();
            foreach (var path in inputPaths)
            {
                Image img = Image.Load(path);
                images.Add(img);
            }

            using (Image result = Image.Create(images.ToArray(), true))
            {
                using (var pdfOptions = new PdfOptions())
                {
                    result.Save(outputPath, pdfOptions);
                }
            }

            foreach (var img in images)
            {
                img.Dispose();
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
 * 1. When you need to combine several CorelDRAW (.cdr) drawings into a single PDF for client review.
 * 2. When automating the generation of a printable catalog that merges multiple design files into one document.
 * 3. When converting a batch of CDR assets into a multipage PDF to embed in a report or presentation.
 * 4. When building a server‑side service that receives CDR uploads and returns a combined PDF for download.
 * 5. When creating archival PDFs that preserve the order of original CDR pages for legal or compliance purposes.
 */
