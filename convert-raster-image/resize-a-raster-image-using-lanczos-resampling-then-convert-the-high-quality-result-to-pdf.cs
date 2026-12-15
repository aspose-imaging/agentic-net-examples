// HOW-TO: Resize PNG with Lanczos Resampling and Save as PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace ImageResizeToPdf
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input/input.png";
                string outputPdfPath = "output/result.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

                using (Image image = Image.Load(inputPath))
                {
                    int newWidth = 800;
                    int newHeight = 600;
                    image.Resize(newWidth, newHeight, ResizeType.LanczosResample);
                    image.Save(outputPdfPath, new PdfOptions());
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
 * 1. When you need to generate a high‑quality PDF brochure from a large PNG thumbnail by first shrinking it with Lanczos resampling to maintain sharpness.
 * 2. When an e‑commerce platform must create printable PDF invoices that include product images resized to a standard 800×600 size using C#.
 * 3. When a document‑management system automatically converts uploaded raster scans into PDF files with consistent dimensions for archival.
 * 4. When a reporting tool prepares PDF charts by resizing source PNG graphs to fit a predefined page layout without losing detail.
 * 5. When a mobile app backend processes user‑uploaded screenshots, resizes them for bandwidth efficiency, and stores them as PDFs for later viewing.
 */
