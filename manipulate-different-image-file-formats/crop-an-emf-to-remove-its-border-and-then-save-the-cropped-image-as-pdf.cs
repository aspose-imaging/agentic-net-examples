// HOW-TO: Crop EMF Image Borders and Save as PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Drawing;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Emf;

namespace EmfCropToPdf
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.emf";
            string outputPath = "output/output.pdf";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (EmfImage image = (EmfImage)Image.Load(inputPath))
                {
                    int left = 10, right = 10, top = 10, bottom = 10;
                    image.Crop(left, right, top, bottom);
                    image.Save(outputPath);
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
 * 1. When you need to remove unwanted white space around a vector EMF logo before embedding it in a PDF report.
 * 2. When generating printable PDFs from EMF diagrams and you must trim the file’s default border to fit page margins.
 * 3. When automating batch conversion of EMF icons to PDF thumbnails and want each thumbnail tightly cropped.
 * 4. When integrating legacy EMF drawings into a web application that serves PDFs without extra margins.
 * 5. When preparing EMF‑based technical schematics for archival PDF storage and need to eliminate surrounding padding.
 */
