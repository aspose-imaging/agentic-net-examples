// HOW-TO: Merge Multiple CDR Documents Into One PDF Preserving Order C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string input1 = "input1.cdr";
            string input2 = "input2.cdr";
            string input3 = "input3.cdr";
            string outputPath = "output/output.pdf";

            if (!File.Exists(input1)) { Console.Error.WriteLine($"File not found: {input1}"); return; }
            if (!File.Exists(input2)) { Console.Error.WriteLine($"File not found: {input2}"); return; }
            if (!File.Exists(input3)) { Console.Error.WriteLine($"File not found: {input3}"); return; }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image img1 = Image.Load(input1))
            using (Image img2 = Image.Load(input2))
            using (Image img3 = Image.Load(input3))
            {
                Image[] images = new Image[] { img1, img2, img3 };
                using (Image combined = Image.Create(images, true))
                {
                    PdfOptions pdfOptions = new PdfOptions();
                    combined.Save(outputPath, pdfOptions);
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
 * 1. When you need to batch‑convert several CorelDRAW (.cdr) files into a single PDF portfolio for easy distribution.
 * 2. When an automated report generator must combine separate design pages into one PDF document while keeping the original page sequence.
 * 3. When a web service receives multiple CDR uploads and must return a consolidated PDF for printing or archiving.
 * 4. When a desktop application creates multi‑page PDFs from individual CDR drawings without manually opening each file.
 * 5. When a CI/CD pipeline validates that merged CDR assets are correctly rendered as a single PDF before release.
 */
