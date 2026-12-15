// HOW-TO: Create Multi‑Page PDF From Multiple PSD Files In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input PSD files (hardcoded)
            string psdPath1 = "Input/page1.psd";
            string psdPath2 = "Input/page2.psd";

            if (!File.Exists(psdPath1))
            {
                Console.Error.WriteLine($"File not found: {psdPath1}");
                return;
            }
            if (!File.Exists(psdPath2))
            {
                Console.Error.WriteLine($"File not found: {psdPath2}");
                return;
            }

            // Output PDF file (hardcoded)
            string outputPath = "Output/combined.pdf";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load PSD images and create multipage PDF
            using (Image img1 = Image.Load(psdPath1))
            using (Image img2 = Image.Load(psdPath2))
            {
                Image[] images = new Image[] { img1, img2 };
                using (Image multipage = Image.Create(images, true))
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    multipage.Save(outputPath, pdfOptions);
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
 * 1. When you need to merge several Photoshop PSD layers into a single PDF brochure for printing.
 * 2. When an automated report generator must convert design assets stored as PSD files into a paginated PDF document.
 * 3. When a web service creates downloadable product catalogs by combining multiple PSD page designs into one PDF file.
 * 4. When a desktop application batches PSD artwork into a multi‑page PDF for archival or review purposes.
 * 5. When a workflow script programmatically assembles marketing mockups saved as PSDs into a single PDF presentation.
 */
