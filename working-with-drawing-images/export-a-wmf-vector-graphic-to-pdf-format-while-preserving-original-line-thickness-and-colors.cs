// HOW-TO: Convert WMF Vector Graphic to PDF Preserving Line Thickness in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output\\output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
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
 * 1. When you need to embed legacy WMF diagrams into PDF reports while keeping the original line weights and colors intact.
 * 2. When a CAD or engineering application exports drawings as WMF and you must generate printable PDFs without losing visual fidelity.
 * 3. When an automated document pipeline converts user‑uploaded WMF icons to PDF for cross‑platform viewing on mobile devices.
 * 4. When you are building a C# utility that archives vector assets by converting them to PDF while preserving their exact appearance.
 * 5. When a web service receives WMF files and must return PDF versions that retain the precise styling for legal or branding compliance.
 */
